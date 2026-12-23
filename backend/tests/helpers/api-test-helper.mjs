import fs from 'node:fs';
import path from 'node:path';
import assert from 'node:assert/strict';

/**
 * Recursively collects all files matching a predicate in a directory.
 */
export function collectFiles(dir, predicate) {
  const results = [];
  if (!fs.existsSync(dir)) return results;

  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    const fullPath = path.join(dir, entry.name);
    if (entry.isDirectory()) {
      results.push(...collectFiles(fullPath, predicate));
    } else if (predicate(fullPath)) {
      results.push(fullPath);
    }
  }
  return results;
}

/**
 * Normalizes a route template (e.g. "/api/campaign/{id:int}" -> "/api/campaign/{param}").
 */
export function normalizeRoute(route) {
  return route
    .replace(/\/+/g, '/')
    .replace(/\/$/, '')
    .replace(/\{[^}]+\}/g, '{param}')
    .toLowerCase();
}

/**
 * Parses all ASP.NET Core [Route] + [HttpGet/Post/Put/Delete/Patch] attributes from C# controllers.
 * Returns a Map<string, Set<string>> mapping normalized route -> Set of HTTP methods.
 */
export function scanBackendRoutes(controllersDir) {
  const routeMap = new Map();
  const files = collectFiles(controllersDir, (f) => f.endsWith('Controller.cs'));

  for (const file of files) {
    const content = fs.readFileSync(file, 'utf8');
    const classMatch = content.match(/class\s+(\w+)Controller\b/);
    if (!classMatch) continue;

    const controllerSlug = classMatch[1].toLowerCase();
    const routeAttrMatch = content.match(/\[Route\("([^"]+)"\)\]/);
    const baseTemplate = routeAttrMatch
      ? routeAttrMatch[1].replace(/\[controller\]/gi, controllerSlug)
      : `api/${controllerSlug}`;

    const baseRoute = baseTemplate.startsWith('/') ? baseTemplate : `/${baseTemplate}`;

    // Match all [HttpMethod] or [HttpMethod("subroute")] blocks preceding a method
    const lines = content.split(/\r?\n/);
    let pendingAttributes = [];

    for (const line of lines) {
      const attrMatches = [...line.matchAll(/\[Http(Get|Post|Put|Delete|Patch)(?:\("([^"]*)"\))?\]/gi)];
      if (attrMatches.length > 0) {
        for (const m of attrMatches) {
          pendingAttributes.push({
            method: m[1].toUpperCase(),
            subRoute: m[2] ?? '',
          });
        }
        continue;
      }

      if (pendingAttributes.length > 0 && /\b(public|private|internal)\b/.test(line)) {
        for (const attr of pendingAttributes) {
          const full = attr.subRoute ? `${baseRoute}/${attr.subRoute}` : baseRoute;
          const norm = normalizeRoute(full);
          if (!routeMap.has(norm)) {
            routeMap.set(norm, new Set());
          }
          routeMap.get(norm).add(attr.method);
        }
        pendingAttributes = [];
      }
    }
  }

  return routeMap;
}

/**
 * Matches a concrete URL path (e.g. "/api/campaign/25") against a normalized route pattern (e.g. "/api/campaign/{param}").
 */
function matchRoutePattern(pattern, concretePath) {
  const pParts = pattern.split('/').filter(Boolean);
  const cParts = concretePath.split('/').filter(Boolean);
  if (pParts.length !== cParts.length) return false;
  return pParts.every((part, i) => part === '{param}' || part === cParts[i]);
}

/**
 * Generic assertion helper: verifies that a given HTTP method + path exists in the scanned backend routes.
 */
export function assertBackendEndpointSupports(routeMap, method, urlPath) {
  const norm = normalizeRoute(urlPath);
  let supportedMethods = routeMap.get(norm);

  if (!supportedMethods) {
    for (const [pattern, methods] of routeMap.entries()) {
      if (matchRoutePattern(pattern, norm)) {
        supportedMethods = methods;
        break;
      }
    }
  }

  assert.ok(
    supportedMethods,
    `Route "${urlPath}" (normalized: "${norm}") does not exist in any backend controller.`
  );
  assert.ok(
    supportedMethods.has(method.toUpperCase()),
    `405 Method Not Allowed risk: "${method.toUpperCase()} ${urlPath}" is not supported! Supported methods: [${[...supportedMethods].join(', ')}]`
  );
}

/**
 * Generic helper to test a CRUD resource's standard endpoints against backend routes.
 * Import this in any test file to validate standard GET/POST/PUT/DELETE endpoints in 1 line.
 */
export function assertCrudContract(routeMap, basePath, { hasGet = true, hasPost = true, hasPut = true, hasDelete = true } = {}) {
  if (hasGet) assertBackendEndpointSupports(routeMap, 'GET', basePath);
  if (hasPost) assertBackendEndpointSupports(routeMap, 'POST', basePath);
  if (hasPut) assertBackendEndpointSupports(routeMap, 'PUT', `${basePath}/1`);
  if (hasDelete) assertBackendEndpointSupports(routeMap, 'DELETE', `${basePath}/1`);
}

/**
 * Generic live HTTP check helper (when running against a live server, e.g. http://localhost:5000).
 * Ensures the endpoint does NOT return 405 Method Not Allowed or 500+ Server Error.
 */
export async function assertLiveEndpointNot405(baseUrl, method, urlPath, { token, body } = {}) {
  const headers = { 'Content-Type': 'application/json' };
  if (token) headers['Authorization'] = `Bearer ${token}`;

  const res = await fetch(`${baseUrl}${urlPath}`, {
    method,
    headers,
    body: body !== undefined ? JSON.stringify(body) : undefined,
  });

  assert.notEqual(res.status, 405, `Live server returned 405 Method Not Allowed for ${method} ${urlPath}`);
  assert.ok(res.status < 500, `Live server returned ${res.status} for ${method} ${urlPath}`);
  return res;
}

import test from 'node:test';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  scanBackendRoutes,
  assertBackendEndpointSupports,
  assertCrudContract,
  assertLiveEndpointNot405,
} from './helpers/api-test-helper.mjs';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const controllersDir = path.resolve(__dirname, '../Api/Controllers');
const routes = scanBackendRoutes(controllersDir);

test('CampaignController supports all CampaignService routes (no 405)', () => {
  assertBackendEndpointSupports(routes, 'GET', '/api/campaign');
  assertBackendEndpointSupports(routes, 'GET', '/api/campaign/my-joined-campaigns');
  assertBackendEndpointSupports(routes, 'POST', '/api/campaign/create');
  assertBackendEndpointSupports(routes, 'PUT', '/api/campaign/25');
  assertBackendEndpointSupports(routes, 'PUT', '/api/campaign/update/25');
  assertBackendEndpointSupports(routes, 'DELETE', '/api/campaign/25');
  assertBackendEndpointSupports(routes, 'DELETE', '/api/campaign/delete/25');
  assertBackendEndpointSupports(routes, 'POST', '/api/campaign/join/ABC123');
});

test('SystemController supports list, details, create, clone, and delete', () => {
  assertBackendEndpointSupports(routes, 'GET', '/api/system');
  assertBackendEndpointSupports(routes, 'GET', '/api/system/1/details');
  assertBackendEndpointSupports(routes, 'POST', '/api/system');
  assertBackendEndpointSupports(routes, 'POST', '/api/system/1/clone');
  assertBackendEndpointSupports(routes, 'DELETE', '/api/system/1');
});

test('Gameplay CRUD controllers expose standard GET/POST/PUT/DELETE routes', () => {
  assertCrudContract(routes, '/api/character-sheet-model');
  assertCrudContract(routes, '/api/class');
  assertCrudContract(routes, '/api/races');
  assertCrudContract(routes, '/api/item');
  assertCrudContract(routes, '/api/spell');
  assertCrudContract(routes, '/api/skill');
  assertCrudContract(routes, '/api/maps');
  assertCrudContract(routes, '/api/currency', { hasPut: false });
  assertBackendEndpointSupports(routes, 'DELETE', '/api/maptokens/1');
});

test('Live server smoke check (if API_URL is provided) does not return 405', { skip: !process.env.API_URL }, async () => {
  const apiUrl = process.env.API_URL;
  await assertLiveEndpointNot405(apiUrl, 'PUT', '/api/campaign/25', { body: {} });
  await assertLiveEndpointNot405(apiUrl, 'DELETE', '/api/campaign/25');
  await assertLiveEndpointNot405(apiUrl, 'GET', '/api/system');
  await assertLiveEndpointNot405(apiUrl, 'POST', '/api/system/1/clone', { body: {} });
});

using Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

/// <summary>
/// Base comum dos controllers autenticados. Centraliza a leitura do usuário
/// logado para evitar cada controller reimplementar o parsing das claims.
/// </summary>
[ApiController]
[Authorize]
public abstract class BaseGameplayController : ControllerBase
{
    /// <summary>Id do usuário autenticado, ou null se o token não o contiver.</summary>
    protected int? GetUserId() => User.GetUserId();
}

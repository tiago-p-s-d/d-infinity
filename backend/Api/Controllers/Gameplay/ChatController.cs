using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Api.Extensions;
using Api.Services;
using Api.Services.Gameplay;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Gameplay;

[Authorize]
[ApiController]
[Route("api/campaigns/{campaignId:int}/[controller]")]
public class ChatController(ChatService chatService, CampaignAccessService access) : BaseGameplayController
{
    private readonly ChatService _chatService = chatService;
    private readonly CampaignAccessService _access = access;

    [HttpGet]
    public async Task<IActionResult> GetMessages([FromRoute] int campaignId, [FromQuery] int count = 50)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        if (!await _access.IsMemberAsync(campaignId, userId.Value)) return Forbid();

        count = Math.Clamp(count, 1, 200);
        var messages = await _chatService.GetRecentMessagesAsync(campaignId, count);
        return Ok(messages);
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromRoute] int campaignId, [FromBody] SendMessageRequest request)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();
        if (!await _access.IsMemberAsync(campaignId, userId.Value)) return Forbid();

        var result = await _chatService.ProcessAndSendMessageAsync(
            campaignId, userId.Value, User.GetUserName(), request.Content);
        return Ok(result);
    }
}

public record SendMessageRequest([Required, MaxLength(2000)] string Content);
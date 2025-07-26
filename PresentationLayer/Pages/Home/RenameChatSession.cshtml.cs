// Copyright (c) Thanh Duy-Steve Author (@thanhduykx) - original contributions. https://github.com/thanhduykx
using BusinessObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PresentationLayer.Models;
using PresentationLayer.Security;
using PresentationLayer.Services;
using ServicesLayer;

namespace PresentationLayer.Pages.Home;

[IgnoreAntiforgeryToken]
[Authorize(Policy = AuthorizationPolicies.ChatAccess)]
public sealed class RenameChatSessionModel : HomePageModelBase
{
    public RenameChatSessionModel(
        ILogger<HomePageModelBase> logger,
        IKnowledgeService knowledge,
        IDocumentIndexingService indexingService,
        IWebPageTextExtractor webPageTextExtractor,
        IRagChatService chatService,
        IUserAccountStore users,
        IWebHostEnvironment environment,
        IDocumentIndexJobQueue indexJobQueue)
        : base(logger, knowledge, indexingService, webPageTextExtractor, chatService, users, environment, indexJobQueue)
    {
    }

    public async Task<IActionResult> OnPostAsync([FromBody] ChatSessionRenameRequest? request, CancellationToken cancellationToken)
    {
        if (request is null || !Guid.TryParse(request.SessionId, out var sessionId))
        {
            return BadRequest(new { error = "Invalid chat session." });
        }

        try
        {
            var session = await _knowledge.RenameSessionAsync(
                sessionId,
                request.Title ?? string.Empty,
                cancellationToken,
                BuildChatSessionOwnerInfo());
            return session is null
                ? NotFound(new { error = "Chat session not found." })
                : new JsonResult(ToSessionSummary(session));
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

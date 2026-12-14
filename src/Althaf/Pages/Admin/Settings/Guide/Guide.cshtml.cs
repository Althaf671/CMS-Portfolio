

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.Pages.Admin.Settings.Guide.Content;
using Althaf.Web.SharedKernel.Interfaces;
using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Settings.Guide;

[EnableRateLimiting(RateLimitingPolicies.LowRateResource)]
public class GuideModel : DashboardPageModel
{
    private static readonly HtmlSanitizer Sanitizer = new();

    public IReadOnlyList<GuideTopic> AllTopics { get; } =
    [
        .. GeneralGuideContent.Topics,
        .. CmsGuideContent.Topics,
        .. CrmGuideContent.Topics,
        .. FileToolsGuideContent.Topics,
        .. SettingsGuideContent.Topics
    ];

    public GuideTopic ActiveTopic { get; private set; } = null!;
    public string SanitizedContent { get; private set; } = string.Empty;
    public GuideTopic? PreviousTopic { get; private set; }
    public GuideTopic? NextTopic { get; private set; }

    public GuideModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService)
        : base(userContext, notyfService, authorizationService)
    {
    }

    public IActionResult OnGet(string? section = null)
    {
        var index = string.IsNullOrWhiteSpace(section)
            ? 0
            : AllTopics
                .Select((t, i) => (t, i))
                .FirstOrDefault(x => string.Equals(x.t.Slug, section, StringComparison.OrdinalIgnoreCase)).i;

        ActiveTopic = AllTopics[index];
        SanitizedContent = Sanitizer.Sanitize(ActiveTopic.HtmlContent);
        PreviousTopic = index > 0 ? AllTopics[index - 1] : null;
        NextTopic = index < AllTopics.Count - 1 ? AllTopics[index + 1] : null;

        return Page();
    }
}

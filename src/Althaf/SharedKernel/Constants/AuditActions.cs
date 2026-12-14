/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.SharedKernel.Constants;

internal static class AuditActions
{
    public const string InquiryCreated = "Inquiry.Created";
    public const string InquiryEdited = "Inquiry.Edited";
    public const string InquiryStatusChanged = "Inquiry.StatusChanged";
    public const string InquiryDeleted = "Inquiry.Deleted";
    public const string InquiryPaymentProofUploaded = "Inquiry.PaymentProofUploaded";

    public const string InvoiceCreated = "Invoice.Created";

    public const string OfferingServiceCreated = "OfferingService.Created";
    public const string OfferingServiceEdited = "OfferingService.Edited";
    public const string OfferingServiceDeleted = "OfferingService.Deleted";
    public const string OfferingServiceActivated = "OfferingService.Activated";
    public const string OfferingServiceDeactivated = "OfferingService.Deactivated";

    public const string OfferingCategoryCreated = "OfferingCategory.Created";
    public const string OfferingCategoryEdited = "OfferingCategory.Edited";
    public const string OfferingCategoryDeleted = "OfferingCategory.Deleted";
    public const string OfferingCategoryActivated = "OfferingCategory.Activated";
    public const string OfferingCategoryDeactivated = "OfferingCategory.Deactivated";

    public const string PortfolioCategoryCreated = "PortfolioCategory.Created";
    public const string PortfolioCategoryEdited = "PortfolioCategory.Edited";
    public const string PortfolioCategoryDeleted = "PortfolioCatergoy.Deleted";
    public const string PortfolioProjectCreated = "PortfolioProject.Created";
    public const string PortfolioProjectEdited = "PortfolioProject.Edited";
    public const string PortfolioProjectDeleted = "PortfolioProject.Deleted";
    public const string PortfolioProjectPublished = "PortfolioProject.Published";
    public const string PortfolioProjectUnpublished = "PortfolioProject.Unpublished";

    public const string AuthLoginSucceeded = "Auth.LoginSucceeded";
    public const string AuthLoginFailed = "Auth.LoginFailed";
    public const string AuthLoggedOut = "Auth.LoggedOut";

    public const string TicketCreatedByAdmin = "Ticket.CreatedByAdmin";
    public const string TicketCreatedByClient = "Ticket.CreatedByClient";
    public const string TicketEdited = "Ticket.Edited";
    public const string TicketClosed = "Ticket.Closed";
    public const string TicketDeleted = "Ticket.Deleted";

    public const string ConversationArchiveCreated = "ConversationArchive.Created";
    public const string ConversationArchiveEdited = "ConversationArchive.Edited";
    public const string ConversationArchiveDeleted = "ConversationArchive.Deleted";
    public const string ConversationArchiveLocked = "ConversationArchive.Locked";
}
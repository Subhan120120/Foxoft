// File: Models/HrEnums.cs
namespace Foxoft.Models
{
    public enum CurrAccType : int
    {
        Customer = 1,
        Supplier = 2,
        Personnel = 3,
        Store = 4,
        CashRegister = 5
    }

    public enum ContactType : int
    {
        Phone = 1,
        Address = 2,
        Email = 3,
        SocialMedia = 4,
        WhatsAppGroup = 5
    }

    public enum OverpaymentMode : byte
    {
        AskEachTime = 0,
        AcceptExactAndReturnChange = 1,
        AcceptAllAsAdvance = 2
    }

    public enum LoyaltyTxnType : byte
    {
        Earn = 1,     // bonus qazanıldı (+)
        Reverse = 2,  // qazanılanı silmək (-)
        Redeem = 3,   // bonus xərcləndi (-)
        Refund = 4,   // xərclənəni qaytarmaq (+)
        Adjust = 5,   // manual düzəliş (+/-)
        Expire = 6    // müddəti bitdi (-)
    }

    public enum PaymentType
    {
        Cash = 1,        // Nağd
        Cashless = 2,    // Nağdsız
        Bonus = 3,       // Bonus
        Commission = 4   // Komissiya
    }

    public enum PaymentKind : int
    {
        Unknown = 0,
        Payment = 1,
        Invoice = 2,
        Installment = 3
    }

    public enum WhatsAppProvider : byte
    {
        Chrome = 0,       
        API = 1 
    }

    public enum CreditTransactionType : byte
    {
        Purchase = 1,  // Satın alma (+)
        Usage = 2      // Xərc (-)
    }

    public enum TransferApprovalStatus : byte
    {
        Pending = 0,       // Gözləmədə (hələ hədəf anbara yazılmayıb)
        Approved = 1,      // Təsdiq olunub (2-ci sətir yaradılıb)
        AutoApproved = 2,  // Avtomatik təsdiq (TransferAutoApprove=true ilə)
        Rejected = 3       // Rədd edilib
    }

    [Flags]
    public enum UseReportAs : byte
    {
        CopyToClipboard = 1,
        OpenPreview = 2,
        CopyToClipboardAndOpenPreview = CopyToClipboard | OpenPreview,
        PrintDialog = 4
    }

}

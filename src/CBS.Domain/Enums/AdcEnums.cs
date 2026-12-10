namespace CBS.Domain.Enums;

public enum AdcChannelType
{
    Atm = 1,
    Crm = 2,
    Pos = 3,
    InternetBanking = 4,
    MobileApp = 5,
    Mfs = 6,
    BinimoyIdtp = 7,
    CallCenter = 8,
    AgentBanking = 9,
    EWallet = 10,
    QrPayment = 11,
    PaymentGateway = 12,
    Kiosk = 13,
    Ivr = 14
}

public enum AdcTransactionStatus
{
    Pending = 1,
    Approved = 2,
    Declined = 3,
    Reversed = 4,
    Disputed = 5,
    Reconciled = 6
}

public enum ReconciliationStatus
{
    Pending = 1,
    Matched = 2,
    DiscrepancyDetected = 3,
    Settled = 4
}

public enum DisputeStatus
{
    Logged = 1,
    UnderInvestigation = 2,
    RefundApproved = 3,
    Rejected = 4
}

public enum ReconAgingBucket
{
    Days1To7 = 1,
    Days8To15 = 2,
    Days16To30 = 3,
    Over30Days = 4
}

public enum AgentOutletStatus
{
    PendingApproval = 1,
    Active = 2,
    Suspended = 3,
    Terminated = 4
}

public enum AgentTransactionType
{
    CashIn = 1,
    CashOut = 2,
    FloatReplenishment = 3,
    UtilityBillPayment = 4,
    RemittancePayout = 5
}

public enum MfsProviderType
{
    Bkash = 1,
    Nagad = 2,
    Rocket = 3,
    Upay = 4,
    Tap = 5,
    BinimoyIdtp = 6,
    OtherEWallet = 7
}

public enum MfsTransferDirection
{
    BankToWallet = 1,
    WalletToBank = 2
}

public enum CardNetworkType
{
    NpsbProprietary = 1,
    Visa = 2,
    Mastercard = 3,
    Amex = 4,
    Jcb = 5,
    UnionPay = 6
}

public enum CardLifecycleStatus
{
    Issued = 1,
    Active = 2,
    TemporaryBlocked = 3,
    Hotlisted = 4,
    Expired = 5
}

public enum MfaDeliveryChannel
{
    Sms = 1,
    Email = 2,
    AppPush = 3
}

public enum AdcSecuritySessionStatus
{
    Active = 1,
    TimedOut = 2,
    LockedOut = 3,
    Terminated = 4
}

public enum CallCenterTicketCategory
{
    CardBlockRequest = 1,
    AtmFailedDispenseDispute = 2,
    ChannelUnlockRequest = 3,
    MfsTransferIssue = 4,
    GeneralInquiry = 5
}

public enum CallCenterTicketStatus
{
    Open = 1,
    InProgress = 2,
    Resolved = 3,
    Escalated = 4
}

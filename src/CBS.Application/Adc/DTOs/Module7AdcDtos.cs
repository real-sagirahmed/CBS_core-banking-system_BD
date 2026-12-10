using CBS.Domain.Enums;

namespace CBS.Application.Adc.DTOs;

// --- 1. Agent Banking DTOs ---
public sealed record RegisterAgentOutletRequest(
    string AgentId,
    string AgentName,
    string OutletCode,
    string MotherBranchCode,
    string District,
    string NidNumber,
    string TradeLicenseNo,
    string FloatAccountNumber,
    decimal InitialFloatBalance,
    decimal MaxFloatCap,
    decimal SingleTransactionLimit,
    decimal DailyCashInLimit,
    decimal DailyCashOutLimit,
    int CommissionRateBps = 25,
    bool RequireBiometricOrOtp = true);

public sealed record AgentOutletDto(
    string AgentId,
    string AgentName,
    string OutletCode,
    string MotherBranchCode,
    string District,
    string FloatAccountNumber,
    decimal CurrentFloatBalance,
    decimal MaxFloatCap,
    decimal SingleTransactionLimit,
    decimal DailyCashInLimit,
    decimal DailyCashOutLimit,
    decimal DailyCashInUsed,
    decimal DailyCashOutUsed,
    decimal TotalAccruedCommission,
    AgentOutletStatus Status);

public sealed record AgentCashTransactionRequest(
    string CustomerAccountNumber,
    decimal Amount,
    string ReferenceId,
    string? BiometricOrOtpToken = null);

public sealed record AgentTransactionResponse(
    string AgentId,
    string OutletCode,
    AgentTransactionType TransactionType,
    string CustomerAccountNumber,
    decimal Amount,
    decimal CommissionEarned,
    decimal AgentRemainingFloat,
    decimal CustomerNewBalance,
    string VoucherNumber);

public sealed record ReplenishAgentFloatRequest(decimal Amount, string ReferenceId);

// --- 2. MFS / E-Wallet / Binimoy DTOs ---
public sealed record LinkMfsWalletRequest(
    string CifNumber,
    string AccountNumber,
    MfsProviderType Provider,
    string WalletIdentifier,
    decimal DailyTransferLimit = 50000m,
    decimal MonthlyTransferLimit = 300000m);

public sealed record MfsWalletLinkDto(
    string LinkId,
    string CifNumber,
    string AccountNumber,
    MfsProviderType Provider,
    string MaskedWalletIdentifier,
    decimal DailyTransferLimit,
    decimal DailyTransferUsed,
    decimal MonthlyTransferLimit,
    decimal MonthlyTransferUsed,
    bool IsVerified,
    bool IsActive);

public sealed record MfsTransferRequest(
    string LinkId,
    MfsTransferDirection Direction,
    decimal Amount,
    string ReferenceId);

public sealed record MfsTransferResponse(
    string LinkId,
    MfsProviderType Provider,
    MfsTransferDirection Direction,
    string AccountNumber,
    string MaskedWalletIdentifier,
    decimal Amount,
    decimal FeeCharged,
    decimal AccountNewBalance,
    string VoucherNumber);

// --- 3. Channel Config & FX Rate DTOs ---
public sealed record UpsertAdcChannelConfigRequest(
    AdcChannelType ChannelType,
    string PaymentMethodCode,
    string ProductCode,
    bool IsEnabled,
    decimal SingleTransactionLimit,
    decimal DailyTransactionLimit,
    int DailyVelocityCountLimit,
    string SettlementGlAccountCode,
    decimal FeeFlat = 0m,
    int FeeRateBps = 0,
    string ForeignCurrencyCode = "USD",
    decimal ChannelFxRateToBdt = 120.00m,
    bool RequiresMfa = true);

public sealed record AdcChannelConfigDto(
    string ConfigId,
    AdcChannelType ChannelType,
    string PaymentMethodCode,
    string ProductCode,
    bool IsEnabled,
    decimal SingleTransactionLimit,
    decimal DailyTransactionLimit,
    int DailyVelocityCountLimit,
    string SettlementGlAccountCode,
    decimal FeeFlat,
    int FeeRateBps,
    string ForeignCurrencyCode,
    decimal ChannelFxRateToBdt,
    bool RequiresMfa,
    DateTime UpdatedAtUtc);

// --- 4. Card Management System (CMS) DTOs ---
public sealed record IssueCardProfileRequest(
    string RawPan,
    CardNetworkType CardNetwork,
    string AccountNumber,
    string CifNumber,
    string CardholderName,
    string ExpiryMonthYear,
    decimal DailyAtmLimit = 100000m,
    decimal DailyPosLimit = 200000m,
    bool EcommerceEnabled = false,
    bool InternationalEnabled = false);

public sealed record UpdateCardStatusRequest(CardLifecycleStatus TargetStatus, string Reason);

public sealed record CardCmsProfileDto(
    string CardId,
    string CardToken,
    string MaskedPan,
    CardNetworkType CardNetwork,
    string AccountNumber,
    string CifNumber,
    string CardholderName,
    CardLifecycleStatus Status,
    decimal DailyAtmLimit,
    decimal DailyPosLimit,
    bool EcommerceEnabled,
    bool InternationalEnabled,
    string ExpiryMonthYear,
    string CmsSyncStatus,
    string? LastCmsSyncReference,
    DateTime? LastCmsSyncedAtUtc);

// --- 5. Security Controls (MFA / Session / Behavioral Anomaly) DTOs ---
public sealed record IssueMfaChallengeRequest(
    string CifNumber,
    AdcChannelType ChannelType,
    MfaDeliveryChannel DeliveryChannel,
    string Destination,
    int ExpiryMinutes = 3,
    int MaxAttempts = 3);

public sealed record MfaChallengeResponse(
    string ChallengeId,
    string CifNumber,
    AdcChannelType ChannelType,
    MfaDeliveryChannel DeliveryChannel,
    string MaskedDestination,
    DateTime ExpiresAtUtc,
    string DemoOtpForTestingOnly);

public sealed record VerifyMfaChallengeRequest(string ChallengeId, string OtpCode);

public sealed record VerifyMfaChallengeResponse(
    string ChallengeId,
    bool Verified,
    bool IsLocked,
    int RemainingAttempts,
    string Message);

public sealed record StartAdcSessionRequest(
    string CifNumber,
    AdcChannelType ChannelType,
    int InactivityTimeoutMinutes = 10,
    int MaxFailedLogins = 3);

public sealed record AdcSessionStatusDto(
    string SessionId,
    string CifNumber,
    AdcChannelType ChannelType,
    AdcSecuritySessionStatus Status,
    int InactivityTimeoutMinutes,
    int FailedLoginCount,
    DateTime LastActivityAtUtc,
    DateTime? TerminatedAtUtc);

public sealed record EvaluateBehavioralAnomalyRequest(
    string CifNumber,
    string AccountNumber,
    AdcChannelType ChannelType,
    decimal ProposedAmount,
    int TransactionHourUtc);

public sealed record BehavioralAnomalyAssessmentDto(
    string CifNumber,
    AdcChannelType ChannelType,
    decimal ProposedAmount,
    int RiskScore,
    bool IsAnomalous,
    IReadOnlyList<string> TriggeredFlags);

// --- 6. Call Center Service Desk DTOs ---
public sealed record CreateCallCenterTicketRequest(
    string CifNumber,
    string? AccountNumber,
    CallCenterTicketCategory Category,
    string Description,
    string? RelatedRrn = null,
    string AssignedAgentId = "CALLCENTER-AGENT-01");

public sealed record ResolveCallCenterTicketRequest(string ResolutionNotes, bool Escalate = false);

public sealed record CallCenterTicketDto(
    string TicketId,
    string CifNumber,
    string? AccountNumber,
    CallCenterTicketCategory Category,
    string Description,
    string? RelatedRrn,
    CallCenterTicketStatus Status,
    string? ResolutionNotes,
    string AssignedAgentId,
    DateTime CreatedAtUtc,
    DateTime? ResolvedAtUtc);

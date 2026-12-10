using CBS.Application.TradeFinance.DTOs;

namespace CBS.Application.Common.Interfaces;

public interface IMasterExportLcService
{
    Task<MasterExportLcResponseDto> RegisterMasterExportLcAsync(RegisterMasterExportLcRequest request, CancellationToken cancellationToken = default);
    Task<MasterExportLcResponseDto> AuthorizeMasterExportLcAsync(string masterLcNumber, AuthorizeMasterExportLcRequest request, CancellationToken cancellationToken = default);
    Task<MasterExportLcResponseDto> GetMasterExportLcAsync(string masterLcNumber, CancellationToken cancellationToken = default);
    Task<B2bLcIssuedResponseDto> IssueB2bLcUnderMasterAsync(string masterLcNumber, OpenB2bLcUnderMasterRequest request, CancellationToken cancellationToken = default);
    Task<MasterExportLcResponseDto> AmendMasterExportLcAsync(string masterLcNumber, AmendMasterLcRequest request, CancellationToken cancellationToken = default);
    Task<MasterExportLcResponseDto> CloseMasterExportLcAsync(string masterLcNumber, CloseMasterLcRequest request, CancellationToken cancellationToken = default);
    Task<MasterLcHistoryReportDto> GetMasterLcHistoryReportAsync(string masterLcNumber, CancellationToken cancellationToken = default);

    // Phase 46 Enterprise Module 5.5 & 5.6 Operations
    Task<EnterpriseB2bLcResponseDto> OpenEnterpriseB2bLcAsync(OpenEnterpriseB2bLcRequest request, CancellationToken cancellationToken = default);
    Task<EnterpriseB2bLcResponseDto?> GetEnterpriseB2bLcAsync(string b2bLcNumber, CancellationToken cancellationToken = default);
    Task<EnterpriseB2bLcResponseDto> RegisterB2bDocumentReceiptAsync(string b2bLcNumber, RegisterB2bDocumentReceiptRequest request, CancellationToken cancellationToken = default);
    Task<EnterpriseB2bLcResponseDto> TagShippingGuaranteeOnB2bAsync(string b2bLcNumber, TagSgOnB2bRequest request, CancellationToken cancellationToken = default);
    Task<EnterpriseB2bLcResponseDto> AddB2bHistoryRemarkAsync(string b2bLcNumber, AddB2bRemarkRequest request, CancellationToken cancellationToken = default);
    Task<EnterpriseB2bLcResponseDto> RetireOrCloseB2bLcAsync(string b2bLcNumber, RetireOrCloseB2bRequest request, CancellationToken cancellationToken = default);
    Task<MasterExportLcResponseDto> ReplaceMasterExportLcWithRlcAsync(string masterLcNumber, ReplaceMasterLcWithRlcRequest request, CancellationToken cancellationToken = default);
    Task<MasterLc360HistoryReportDto> GetMasterLc360HistoryReportAsync(string masterLcNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EnterpriseB2bLcResponseDto>> GetOutstandingB2bReportAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<B2bExceptionReportItemDto>> GetB2bExceptionReportAsync(DateOnly asOfDate, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TradeCommonClauseDto>> GetStandardClausesAsync(CancellationToken cancellationToken = default);
    Task<TradeCommonClauseDto> CreateStandardClauseAsync(CreateTradeCommonClauseRequest request, CancellationToken cancellationToken = default);
}

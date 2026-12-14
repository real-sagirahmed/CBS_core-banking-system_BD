using CBS.Application.Accounts.Commands;
using CBS.Application.Accounts.Services;
using CBS.Application.BranchCash;
using CBS.Application.BranchCash.Commands;
using CBS.Application.Common.Interfaces;
using CBS.Application.Corporate.Commands;
using CBS.Application.Customers;
using CBS.Application.GeneralLedger.Services;
using CBS.Application.Governance.Services;
using CBS.Application.Lending.Demand;
using CBS.Application.Lending.Demand.Commands;
using CBS.Application.Remittance;
using CBS.Application.Reporting;
using CBS.Application.Reporting.Services;
using CBS.Application.Security;
using CBS.Application.Security.Services;
using CBS.Application.Shariah;
using CBS.Application.Shariah.Commands;
using CBS.Application.Specialized;
using CBS.Application.Specialized.Commands;
using CBS.Application.TradeFinance;
using CBS.Application.TradeFinance.Commands;
using CBS.Application.TradeFinance.Services;
using CBS.Application.Reconciliation;
using CBS.Application.Reconciliation.Services;
using CBS.Application.StandingInstructions.Commands;
using CBS.Application.Training;
using CBS.Application.Training.Commands;
using CBS.Application.Training.Services;
using CBS.Infrastructure.Accounts;
using CBS.Infrastructure.GeneralLedger;
using CBS.Infrastructure.Persistence;
using CBS.Infrastructure.Persistence.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CBS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCbsPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var pgConnectionString = configuration.GetConnectionString("PostgreSql")
                                 ?? configuration["PostgreSql:ConnectionString"];

        if (!string.IsNullOrWhiteSpace(pgConnectionString))
        {
            services.AddDbContext<CbsDbContext>(options =>
            {
                options.UseNpgsql(pgConnectionString);
            });
        }
        else
        {
            // Resilient In-Memory SQLite Relational Database:
            // An open SqliteConnection as Singleton ensures isolated in-memory DB per WebApp instance
            // without Windows file locking or dirty state between tests.
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();
            services.AddSingleton(connection);

            services.AddDbContext<CbsDbContext>((sp, options) =>
            {
                var conn = sp.GetRequiredService<SqliteConnection>();
                options.UseSqlite(conn);
            });
        }

        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IAccountRepository, EfAccountRepository>();
        services.AddScoped<ITellerDrawerRepository, EfTellerDrawerRepository>();
        services.AddScoped<ICustomerRepository, EfCustomerRepository>();
        services.AddScoped<IFinancialVoucherRepository, EfFinancialVoucherRepository>();
        services.AddScoped<IChartOfAccountsRepository, EfChartOfAccountsRepository>();
        services.AddScoped<IGeneralLedgerService, GeneralLedgerService>();
        services.AddScoped<IDepositLifecycleService, DepositLifecycleService>();
        services.AddScoped<ILoanAccountRepository, EfLoanAccountRepository>();
        services.AddScoped<ITradeFinanceRepository, EfTradeFinanceRepository>();
        services.AddScoped<IImportTradeFinanceRepository, EfImportTradeFinanceRepository>();
        services.AddScoped<IImportTradeFinanceService, ImportTradeFinanceService>();
        services.AddScoped<IExportTradeFinanceRepository, EfExportTradeFinanceRepository>();
        services.AddScoped<IExportTradeFinanceService, ExportTradeFinanceService>();
        services.AddScoped<ITreasuryRepository, EfTreasuryRepository>();
        services.AddScoped<ITreasuryDerivativeAndSsiRepository, EfTreasuryDerivativeAndSsiRepository>();
        services.AddScoped<ITreasuryDerivativeAndSsiService, CBS.Application.Treasury.Services.TreasuryDerivativeAndSsiService>();
        services.AddScoped<ISecurityAuditRepository, EfSecurityAuditRepository>();
        services.AddScoped<IAiKnowledgeRepository, EfAiKnowledgeRepository>();
        services.AddScoped<IAdcRepository, EfAdcRepository>();
        services.AddScoped<IModule7AdcRepository, EfModule7AdcRepository>();
        services.AddScoped<CBS.Application.Adc.Services.IModule7AdcService, CBS.Application.Adc.Services.Module7AdcService>();
        services.AddScoped<IModule8CrmRepository, EfModule8CrmRepository>();
        services.AddScoped<CBS.Application.Customers.Services.IModule8CrmService, CBS.Application.Customers.Services.Module8CrmService>();
        services.AddScoped<IReconciliationRepository, EfReconciliationRepository>();
        services.AddScoped<IChequeClearingRepository, EfChequeClearingRepository>();
        services.AddScoped<IBeftnRepository, EfBeftnRepository>();
        services.AddScoped<IRtgsRepository, EfRtgsRepository>();
        services.AddScoped<IRemittanceInstrumentRepository, EfRemittanceInstrumentRepository>();
        services.AddScoped<ISecurityStationeryRepository, EfSecurityStationeryRepository>();
        services.AddScoped<IBranchOperatingDayRepository, EfBranchOperatingDayRepository>();
        services.AddScoped<IStandingInstructionRepository, EfStandingInstructionRepository>();
        services.AddScoped<IChequeBookRepository, EfChequeBookRepository>();
        services.AddScoped<ITermDepositRepository, EfTermDepositRepository>();
        services.AddScoped<IDpsRepository, EfDpsRepository>();
        services.AddScoped<IDepositLienRepository, EfDepositLienRepository>();
        services.AddScoped<IForeignRemittanceRepository, EfForeignRemittanceRepository>();
        services.AddScoped<ICrmRepository, EfCrmRepository>();
        services.AddScoped<IModule8CrmRepository, EfModule8CrmRepository>();
        services.AddScoped<CBS.Application.Customers.Services.IModule8CrmService, CBS.Application.Customers.Services.Module8CrmService>();
        services.AddScoped<ISystemAdminRepository, EfSystemAdminRepository>();
        services.AddScoped<IMisReportingRepository, EfMisReportingRepository>();
        services.AddScoped<ITrainingAndAwarenessRepository, EfTrainingAndAwarenessRepository>();
        services.AddScoped<TrainingAndAwarenessCommandHandler>();
        services.AddScoped<BbrpdMasterComplianceService>();
        services.AddScoped<IShariahComplianceRepository, EfShariahComplianceRepository>();
        services.AddScoped<ShariahCommandHandler>();
        services.AddScoped<ISpecializedBankingRepository, EfSpecializedBankingRepository>();
        services.AddScoped<SpecializedBankingCommandHandler>();
        services.AddScoped<IDemandLoanRepository, EfDemandLoanRepository>();
        services.AddScoped<DemandLoanCommandHandler>();
        services.AddScoped<ISecurityDepositReceiptRepository, EfSecurityDepositReceiptRepository>();
        services.AddScoped<SecurityDepositReceiptCommandHandler>();
        services.AddScoped<IBankGuaranteeRepository, EfBankGuaranteeRepository>();
        services.AddScoped<BankGuaranteeCommandHandler>();
        services.AddScoped<IReconciliationAgingRepository, EfReconciliationAgingRepository>();
        services.AddScoped<ReconciliationAgingService>();
        services.AddScoped<IBranchVaultRepository, EfBranchVaultRepository>();
        services.AddScoped<BranchVaultCommandHandler>();
        services.AddScoped<MultiAccountSweepCommandHandler>();
        services.AddScoped<IAccountRestraintRepository, EfAccountRestraintRepository>();
        services.AddScoped<AccountRestraintCommandHandler>();
        services.AddScoped<AccountClosingCommandHandler>();
        services.AddScoped<IBulkCorporateBatchRepository, EfBulkCorporateBatchRepository>();
        services.AddScoped<BulkCorporateCommandHandler>();
        services.AddScoped<IAccountLedgerRepository, EfAccountLedgerRepository>();
        services.AddScoped<IStatutoryCertificateRepository, EfStatutoryCertificateRepository>();
        services.AddScoped<ICustomerDocumentRecordRepository, EfCustomerDocumentRecordRepository>();
        services.AddScoped<IAccountStatementService, CBS.Application.Accounts.Services.AccountStatementService>();
        services.AddScoped<ISwiftStatementGenerator, CBS.Application.Accounts.Services.SwiftStatementGenerator>();
        services.AddScoped<ICustomerDocumentComplianceService, CBS.Application.Customers.Services.CustomerDocumentComplianceService>();
        services.AddScoped<IMasterExportLcRepository, EfMasterExportLcRepository>();
        services.AddScoped<ITradeTransactionProfileRepository, EfTradeTransactionProfileRepository>();
        services.AddScoped<ITbmlPriceBenchmarkRepository, EfTbmlPriceBenchmarkRepository>();
        services.AddScoped<ITbmlAlertRepository, EfTbmlAlertRepository>();
        services.AddScoped<IVesselTrackingRepository, EfVesselTrackingRepository>();
        services.AddScoped<IMasterExportLcService, CBS.Application.TradeFinance.Services.MasterExportLcService>();
        services.AddScoped<ITbmlPreventionService, CBS.Application.TradeFinance.Services.TbmlPreventionService>();
        services.AddScoped<ILoanRescheduleRepository, EfLoanRescheduleRepository>();
        services.AddScoped<ILoanWriteOffRepository, EfLoanWriteOffRepository>();
        services.AddScoped<IQualitativeJudgmentRepository, EfQualitativeJudgmentRepository>();
        services.AddScoped<ILoanClassificationService, CBS.Application.Lending.Services.LoanClassificationService>();
        services.AddScoped<ITreasuryLimitRepository, EfTreasuryLimitRepository>();
        services.AddScoped<IMtmRevaluationRepository, EfMtmRevaluationRepository>();
        services.AddScoped<INostroReconciliationRepository, EfNostroReconciliationRepository>();
        services.AddScoped<IStatutoryReserveRepository, EfStatutoryReserveRepository>();
        services.AddScoped<ITreasuryManagementService, CBS.Application.Treasury.Services.TreasuryManagementService>();
        services.AddScoped<ICustomerRiskAssessmentRepository, EfCustomerRiskAssessmentRepository>();
        services.AddScoped<ISanctionScreeningRepository, EfSanctionScreeningRepository>();
        services.AddScoped<IFatcaComplianceRepository, EfFatcaComplianceRepository>();
        services.AddScoped<IBorrowerIcrrRepository, EfBorrowerIcrrRepository>();
        services.AddScoped<ICrmComplianceService, CBS.Application.Customers.Services.CrmComplianceService>();
        services.AddScoped<IChequeDishonourRepository, EfChequeDishonourRepository>();
        services.AddScoped<IBillForCollectionRepository, EfBillForCollectionRepository>();
        services.AddScoped<IInlandBillPurchasedRepository, EfInlandBillPurchasedRepository>();
        services.AddScoped<IClearingAndBillsService, CBS.Application.Clearing.Services.ClearingAndBillsService>();
        services.AddScoped<ICustomerTransactionProfileRepository, EfCustomerTransactionProfileRepository>();
        services.AddScoped<IAdcReconciliationRepository, EfAdcReconciliationRepository>();
        services.AddScoped<ICrmAndAdcReconciliationService, CBS.Application.Crm.Services.CrmAndAdcReconciliationService>();
        services.AddScoped<ITransactionAnomalyRepository, EfTransactionAnomalyRepository>();
        services.AddScoped<IBreakGlassSessionRepository, EfBreakGlassSessionRepository>();
        services.AddScoped<IDailyEodBalancingRepository, EfDailyEodBalancingRepository>();
        services.AddScoped<IGovernanceAndProofingService, GovernanceAndProofingService>();
        services.AddScoped<IRemittanceIncentiveRepository, EfRemittanceIncentiveRepository>();
        services.AddScoped<IDailyCleanCashRepository, EfDailyCleanCashRepository>();
        services.AddScoped<IEnterpriseReportingService, EnterpriseReportingService>();
        services.AddScoped<IUserDoaProfileRepository, EfUserDoaProfileRepository>();
        services.AddScoped<ITemporaryDelegationRepository, EfTemporaryDelegationRepository>();
        services.AddScoped<IUserPasswordCredentialRepository, EfUserPasswordCredentialRepository>();
        services.AddScoped<ISystemAdministrationService, SystemAdministrationService>();
        services.AddScoped<IUserActiveSessionRepository, EfUserActiveSessionRepository>();
        services.AddScoped<IAdminChangeRequestRepository, EfAdminChangeRequestRepository>();
        services.AddScoped<IBankGlobalParametersRepository, EfBankGlobalParametersRepository>();
        services.AddScoped<IEnterpriseAdministrationService, EnterpriseAdministrationService>();
        services.AddScoped<IBackValueTransactionRepository, EfBackValueTransactionRepository>();
        services.AddScoped<IBackValueAuditJournalRepository, EfBackValueAuditJournalRepository>();
        services.AddScoped<ILinkedReversalRepository, EfLinkedReversalRepository>();
        services.AddScoped<IBackValueGovernanceService, CBS.Application.BackValue.Services.BackValueGovernanceService>();
        services.AddScoped<IPaymentInstrumentRepository, EfPaymentInstrumentRepository>();
        services.AddScoped<IPaymentInstrumentStockRepository, EfPaymentInstrumentStockRepository>();
        services.AddScoped<IPaymentInstrumentService, CBS.Application.PaymentInstruments.Services.PaymentInstrumentService>();
        services.AddScoped<ITelegraphicTransferRepository, EfTelegraphicTransferRepository>();
        services.AddScoped<ITelegraphicTransferService, CBS.Application.TelegraphicTransfers.Services.TelegraphicTransferService>();
        services.AddScoped<IContinuousLoanRepository, EfContinuousLoanRepository>();
        services.AddScoped<IContinuousLoanService, CBS.Application.Lending.Continuous.Services.ContinuousLoanService>();
        services.AddScoped<IFixedTermLoanRepository, EfFixedTermLoanRepository>();
        services.AddScoped<IFixedTermLoanService, CBS.Application.Lending.Term.Services.FixedTermLoanService>();
        services.AddScoped<CBS.Application.Lending.Quard.IQuardLoanRepository, EfQuardLoanRepository>();
        services.AddScoped<CBS.Application.Lending.Quard.Services.IQuardLoanService, CBS.Application.Lending.Quard.Services.QuardLoanService>();
        services.AddScoped<CBS.Application.ForeignRemittance.ICfrcRemittanceRepository, EfCfrcRemittanceRepository>();
        services.AddScoped<CBS.Application.ForeignRemittance.Services.ICfrcRemittanceService, CBS.Application.ForeignRemittance.Services.CfrcRemittanceService>();
        services.AddScoped<CBS.Application.TradeFinance.Services.IBankGuaranteeService, CBS.Application.TradeFinance.Services.BankGuaranteeService>();
        services.AddScoped<CBS.Application.TradeFinance.IBackToBackLcRepository, EfBackToBackLcRepository>();
        services.AddHttpClient();

        return services;
    }

    public static void InitializeCbsDatabase(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CbsDbContext>();

        // ARCHITECTURAL INTENT: PostgreSQL production databases use EF Core Migrations
        // to preserve existing data across schema updates. In-Memory SQLite test instances
        // continue using EnsureCreated() for fast isolated execution.
        if (dbContext.Database.IsNpgsql())
        {
            dbContext.Database.Migrate();
        }
        else
        {
            dbContext.Database.EnsureCreated();
        }

        var coaRepo = scope.ServiceProvider.GetRequiredService<IChartOfAccountsRepository>();
        coaRepo.SeedDefaultAccountsAsync().GetAwaiter().GetResult();

        var aiRepo = scope.ServiceProvider.GetRequiredService<IAiKnowledgeRepository>() as EfAiKnowledgeRepository;
        aiRepo?.EnsureSeededAsync().GetAwaiter().GetResult();

        // Seed default ATM terminal for ADC testing
        var adcRepo = scope.ServiceProvider.GetRequiredService<IAdcRepository>();
        var existingAtm = adcRepo.GetTerminalByIdAsync("ATM-001").GetAwaiter().GetResult();
        if (existingAtm is null)
        {
            var defaultAtm = new CBS.Domain.Adc.AtmTerminal("ATM-001", "Motijheel Main Branch ATM 01", "0101", "Dhaka", 1000000m, 5000000m);
            adcRepo.AddTerminalAsync(defaultAtm).GetAwaiter().GetResult();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            uow.SaveChangesAsync().GetAwaiter().GetResult();
        }

        // Seed default TBML Price Benchmarks (BRPD Circular 12 Module 5.7.6 Uniform Template)
        var benchmarkRepo = scope.ServiceProvider.GetRequiredService<ITbmlPriceBenchmarkRepository>();
        var cotton = benchmarkRepo.GetByHsCodeAsync("5201.00").GetAwaiter().GetResult();
        if (cotton is null)
        {
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            benchmarkRepo.AddAsync(new CBS.Domain.TradeFinance.TbmlPriceBenchmark(
                Guid.NewGuid(), "5201.00", "Raw Cotton", "KG", 2.00m, 2.50m,
                CBS.Domain.ValueObjects.Currency.USD, new DateOnly(2026, 1, 1), "ICAC Monthly Cotton Price Index")).GetAwaiter().GetResult();

            benchmarkRepo.AddAsync(new CBS.Domain.TradeFinance.TbmlPriceBenchmark(
                Guid.NewGuid(), "5205.12", "Cotton Yarn Single Combed", "KG", 3.00m, 4.50m,
                CBS.Domain.ValueObjects.Currency.USD, new DateOnly(2026, 1, 1), "BTMA Price Benchmark")).GetAwaiter().GetResult();

            benchmarkRepo.AddAsync(new CBS.Domain.TradeFinance.TbmlPriceBenchmark(
                Guid.NewGuid(), "6109.10", "Men's Cotton T-Shirts", "PC", 4.00m, 8.00m,
                CBS.Domain.ValueObjects.Currency.USD, new DateOnly(2026, 1, 1), "BGMEA Minimum Export Benchmark")).GetAwaiter().GetResult();

            uow.SaveChangesAsync().GetAwaiter().GetResult();
        }

        // Seed Standard Trade Common Clauses (BRPD Circular 12 Module 5.5.1-xxxiv)
        var b2bRepo = scope.ServiceProvider.GetRequiredService<CBS.Application.TradeFinance.IBackToBackLcRepository>();
        var existingClauses = b2bRepo.GetAllCommonClausesAsync().GetAwaiter().GetResult();
        if (existingClauses.Count == 0)
        {
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            b2bRepo.AddCommonClauseAsync(new CBS.Domain.TradeFinance.TradeCommonClause(
                Guid.NewGuid(), "DOC-ORIGIN", "Certificate of Origin",
                "CERTIFICATE OF ORIGIN IN DUPLICATE ISSUED BY CHAMBER OF COMMERCE OF EXPORTING COUNTRY REQUIRED.")).GetAwaiter().GetResult();
            b2bRepo.AddCommonClauseAsync(new CBS.Domain.TradeFinance.TradeCommonClause(
                Guid.NewGuid(), "NO-TRANS", "Transshipment Prohibited",
                "TRANSSHIPMENT STRICTLY PROHIBITED; BILL OF LADING MUST EVIDENCE DIRECT VESSEL SHIPMENT.")).GetAwaiter().GetResult();
            b2bRepo.AddCommonClauseAsync(new CBS.Domain.TradeFinance.TradeCommonClause(
                Guid.NewGuid(), "B2B-LIEN", "Master LC Lien Clause",
                "THIS BACK-TO-BACK CREDIT IS ESTABLISHED UNDER LIEN OF MASTER EXPORT LC; PAYMENT REALIZED FROM EXPORT PROCEEDS.")).GetAwaiter().GetResult();
            b2bRepo.AddCommonClauseAsync(new CBS.Domain.TradeFinance.TradeCommonClause(
                Guid.NewGuid(), "PSI-CERT", "Pre-Shipment Inspection",
                "CLEAN REPORT OF FINDINGS (CRF) / PSI CERTIFICATE ISSUED BY APPROVED INSPECTION AGENCY MANDATORY.")).GetAwaiter().GetResult();
            b2bRepo.AddCommonClauseAsync(new CBS.Domain.TradeFinance.TradeCommonClause(
                Guid.NewGuid(), "LOCAL-MI", "Local Merchant Invoice",
                "LOCAL BTB DELIVERY CHALLAN & MERCHANT INVOICE COUNTERSIGNED BY EXPORTING GARMENTS FACTORY REQUIRED.")).GetAwaiter().GetResult();
            uow.SaveChangesAsync().GetAwaiter().GetResult();
        }
    }
}

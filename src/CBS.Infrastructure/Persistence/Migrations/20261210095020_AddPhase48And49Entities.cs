using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CBS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase48And49Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cumulative_coupon_received_json",
                table: "treasury_securities",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "is_redeemed",
                table: "treasury_securities",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_coupon_date",
                table: "treasury_securities",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "last_reclassification_reason",
                table: "treasury_securities",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "redeemed_at_utc",
                table: "treasury_securities",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "regulatory_approval_ref",
                table: "treasury_securities",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "benchmark_market_rate",
                table: "treasury_deals",
                type: "numeric(18,6)",
                precision: 18,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cancellation_reason",
                table: "treasury_deals",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "cancelled_at_utc",
                table: "treasury_deals",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cancelled_by_user_id",
                table: "treasury_deals",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "far_exchange_rate",
                table: "treasury_deals",
                type: "numeric(18,6)",
                precision: 18,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "far_secondary_amount_json",
                table: "treasury_deals",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "far_value_date",
                table: "treasury_deals",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mt392_cancellation_reference",
                table: "treasury_deals",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "off_market_override_justification",
                table: "treasury_deals",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "off_market_rate_status",
                table: "treasury_deals",
                type: "character varying(40)",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "off_market_variance_percent",
                table: "treasury_deals",
                type: "numeric(10,4)",
                precision: 10,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "swap_points",
                table: "treasury_deals",
                type: "numeric(18,6)",
                precision: 18,
                scale: 6,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AdcChannelConfigs",
                columns: table => new
                {
                    ConfigId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ChannelType = table.Column<int>(type: "integer", nullable: false),
                    PaymentMethodCode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ProductCode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    SingleTransactionLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyTransactionLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyVelocityCountLimit = table.Column<int>(type: "integer", nullable: false),
                    SettlementGlAccountCode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    FeeFlat = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FeeRateBps = table.Column<int>(type: "integer", nullable: false),
                    ForeignCurrencyCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ChannelFxRateToBdt = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    RequiresMfa = table.Column<bool>(type: "boolean", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdcChannelConfigs", x => x.ConfigId);
                });

            migrationBuilder.CreateTable(
                name: "AdcMfaChallenges",
                columns: table => new
                {
                    ChallengeId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ChannelType = table.Column<int>(type: "integer", nullable: false),
                    DeliveryChannel = table.Column<int>(type: "integer", nullable: false),
                    MaskedDestination = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    OtpHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    FailedAttempts = table.Column<int>(type: "integer", nullable: false),
                    MaxAttempts = table.Column<int>(type: "integer", nullable: false),
                    IsVerified = table.Column<bool>(type: "boolean", nullable: false),
                    IsLocked = table.Column<bool>(type: "boolean", nullable: false),
                    IssuedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdcMfaChallenges", x => x.ChallengeId);
                });

            migrationBuilder.CreateTable(
                name: "AdcSecuritySessions",
                columns: table => new
                {
                    SessionId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ChannelType = table.Column<int>(type: "integer", nullable: false),
                    InactivityTimeoutMinutes = table.Column<int>(type: "integer", nullable: false),
                    FailedLoginCount = table.Column<int>(type: "integer", nullable: false),
                    MaxFailedLogins = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastActivityAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TerminatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdcSecuritySessions", x => x.SessionId);
                });

            migrationBuilder.CreateTable(
                name: "AgentOutlets",
                columns: table => new
                {
                    AgentId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    AgentName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    OutletCode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    MotherBranchCode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    District = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    NidNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    TradeLicenseNo = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    FloatAccountNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CurrentFloatBalance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MaxFloatCap = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SingleTransactionLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyCashInLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyCashOutLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyCashInUsed = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyCashOutUsed = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    LastLimitResetDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CommissionRateBps = table.Column<int>(type: "integer", nullable: false),
                    TotalAccruedCommission = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    RequireBiometricOrOtp = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    SuspensionReason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgentOutlets", x => x.AgentId);
                });

            migrationBuilder.CreateTable(
                name: "CallCenterServiceTickets",
                columns: table => new
                {
                    TicketId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    AccountNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    RelatedRrn = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ResolutionNotes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    AssignedAgentId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ResolvedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CallCenterServiceTickets", x => x.TicketId);
                });

            migrationBuilder.CreateTable(
                name: "CardCmsProfiles",
                columns: table => new
                {
                    CardId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CardToken = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    MaskedPan = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CardNetwork = table.Column<int>(type: "integer", nullable: false),
                    AccountNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CardholderName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    DailyAtmLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyPosLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    EcommerceEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    InternationalEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    ExpiryMonthYear = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    CmsSyncStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    LastCmsSyncReference = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    LastCmsSyncedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    BlockReason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardCmsProfiles", x => x.CardId);
                });

            migrationBuilder.CreateTable(
                name: "MfsWalletLinks",
                columns: table => new
                {
                    LinkId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    AccountNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Provider = table.Column<int>(type: "integer", nullable: false),
                    WalletIdentifier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MaskedWalletIdentifier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DailyTransferLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DailyTransferUsed = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MonthlyTransferLimit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MonthlyTransferUsed = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    LastResetDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsVerified = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MfsWalletLinks", x => x.LinkId);
                });

            migrationBuilder.CreateTable(
                name: "treasury_counterparty_ssis",
                columns: table => new
                {
                    ssi_id = table.Column<Guid>(type: "uuid", nullable: false),
                    counterparty_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    correspondent_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    nostro_account_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    routing_info = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treasury_counterparty_ssis", x => x.ssi_id);
                });

            migrationBuilder.CreateTable(
                name: "treasury_derivative_repo_contracts",
                columns: table => new
                {
                    contract_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    contract_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    counterparty_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    counterparty_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    notional_or_principal_json = table.Column<string>(type: "text", nullable: false),
                    fixed_or_repo_rate = table.Column<decimal>(type: "numeric(9,4)", precision: 9, scale: 4, nullable: false),
                    floating_benchmark = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    fixed_benchmark_rate = table.Column<decimal>(type: "numeric(9,4)", precision: 9, scale: 4, nullable: true),
                    day_count_base = table.Column<int>(type: "integer", nullable: false),
                    start_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    maturity_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    collateral_isin = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    collateral_face_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    haircut_percentage = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    repurchase_amount_json = table.Column<string>(type: "text", nullable: true),
                    net_settlement_amount_json = table.Column<string>(type: "text", nullable: true),
                    settlement_direction = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    created_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    settled_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    settled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treasury_derivative_repo_contracts", x => x.contract_reference);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdcChannelConfigs_ChannelType_ProductCode",
                table: "AdcChannelConfigs",
                columns: new[] { "ChannelType", "ProductCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgentOutlets_OutletCode",
                table: "AgentOutlets",
                column: "OutletCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CallCenterServiceTickets_CifNumber",
                table: "CallCenterServiceTickets",
                column: "CifNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CardCmsProfiles_CardToken",
                table: "CardCmsProfiles",
                column: "CardToken");

            migrationBuilder.CreateIndex(
                name: "IX_CardCmsProfiles_CifNumber",
                table: "CardCmsProfiles",
                column: "CifNumber");

            migrationBuilder.CreateIndex(
                name: "IX_MfsWalletLinks_CifNumber",
                table: "MfsWalletLinks",
                column: "CifNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdcChannelConfigs");

            migrationBuilder.DropTable(
                name: "AdcMfaChallenges");

            migrationBuilder.DropTable(
                name: "AdcSecuritySessions");

            migrationBuilder.DropTable(
                name: "AgentOutlets");

            migrationBuilder.DropTable(
                name: "CallCenterServiceTickets");

            migrationBuilder.DropTable(
                name: "CardCmsProfiles");

            migrationBuilder.DropTable(
                name: "MfsWalletLinks");

            migrationBuilder.DropTable(
                name: "treasury_counterparty_ssis");

            migrationBuilder.DropTable(
                name: "treasury_derivative_repo_contracts");

            migrationBuilder.DropColumn(
                name: "cumulative_coupon_received_json",
                table: "treasury_securities");

            migrationBuilder.DropColumn(
                name: "is_redeemed",
                table: "treasury_securities");

            migrationBuilder.DropColumn(
                name: "last_coupon_date",
                table: "treasury_securities");

            migrationBuilder.DropColumn(
                name: "last_reclassification_reason",
                table: "treasury_securities");

            migrationBuilder.DropColumn(
                name: "redeemed_at_utc",
                table: "treasury_securities");

            migrationBuilder.DropColumn(
                name: "regulatory_approval_ref",
                table: "treasury_securities");

            migrationBuilder.DropColumn(
                name: "benchmark_market_rate",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "cancellation_reason",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "cancelled_at_utc",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "cancelled_by_user_id",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "far_exchange_rate",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "far_secondary_amount_json",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "far_value_date",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "mt392_cancellation_reference",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "off_market_override_justification",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "off_market_rate_status",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "off_market_variance_percent",
                table: "treasury_deals");

            migrationBuilder.DropColumn(
                name: "swap_points",
                table: "treasury_deals");
        }
    }
}

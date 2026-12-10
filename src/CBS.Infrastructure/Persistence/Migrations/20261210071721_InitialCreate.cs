using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CBS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "account_ledger_entries",
                columns: table => new
                {
                    entry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    value_date = table.Column<DateOnly>(type: "date", nullable: false),
                    booking_time_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    voucher_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    transaction_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    balance_after = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    balance_after_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    narration = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    reference_number = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_account_ledger_entries", x => x.entry_id);
                });

            migrationBuilder.CreateTable(
                name: "account_restraints",
                columns: table => new
                {
                    restraint_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    restraint_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    scope = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    hold_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    reason_category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    narrative_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    issuing_authority = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    reference_case_no = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    placed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    authorized_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    released_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    release_auth_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    released_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    release_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    foreclosed_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    foreclosed_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    foreclosed_settlement_gl = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    foreclosed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_account_restraints", x => x.restraint_id);
                });

            migrationBuilder.CreateTable(
                name: "account_signatory_mandates",
                columns: table => new
                {
                    mandate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    operational_rule = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    single_signatory_threshold_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    signatories_json = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    effective_from_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_account_signatory_mandates", x => x.mandate_id);
                });

            migrationBuilder.CreateTable(
                name: "adc_reconciliation_batches",
                columns: table => new
                {
                    batch_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    network = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    reconciliation_date = table.Column<DateOnly>(type: "date", nullable: false),
                    settlement_gl_account = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    suspense_gl_account = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    total_records = table.Column<int>(type: "integer", nullable: false),
                    total_matched = table.Column<int>(type: "integer", nullable: false),
                    total_mismatched = table.Column<int>(type: "integer", nullable: false),
                    total_discrepancy_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    created_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    entries_json = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'[]'"),
                    vouchers_json = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'[]'"),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adc_reconciliation_batches", x => x.batch_id);
                });

            migrationBuilder.CreateTable(
                name: "adc_transactions",
                columns: table => new
                {
                    transaction_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    channel_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    terminal_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    card_number_masked = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    stan = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    rrn = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    iso_response_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    terminal_cash_reflected = table.Column<bool>(type: "boolean", nullable: false),
                    narrative = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    voucher_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    created_at_ticks = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adc_transactions", x => x.transaction_id);
                });

            migrationBuilder.CreateTable(
                name: "admin_action_proposals",
                columns: table => new
                {
                    proposal_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    target_entity_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    proposal_payload_json = table.Column<string>(type: "text", nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    proposed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    reviewed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    review_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admin_action_proposals", x => x.proposal_id);
                });

            migrationBuilder.CreateTable(
                name: "admin_audit_journals",
                columns: table => new
                {
                    journal_id = table.Column<Guid>(type: "uuid", nullable: false),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    entity_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    actor_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    workstation_ip = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    timestamp_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    old_value_json = table.Column<string>(type: "text", nullable: true),
                    new_value_json = table.Column<string>(type: "text", nullable: true),
                    remarks = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admin_audit_journals", x => x.journal_id);
                });

            migrationBuilder.CreateTable(
                name: "admin_change_requests",
                columns: table => new
                {
                    request_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    category = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    change_description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    change_payload_json = table.Column<string>(type: "text", nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    maker_branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    checker_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    actioned_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    rejection_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "bytea", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admin_change_requests", x => x.request_id);
                });

            migrationBuilder.CreateTable(
                name: "agricultural_loan_facilities",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    krishi_card_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    farmer_savings_account = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    crop_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    land_porcha_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    union_parishad_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sanction_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    outstanding_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_simple_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_charges_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    annual_interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    sanction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    harvest_maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    disbursed_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_non_accrual = table.Column<bool>(type: "boolean", nullable: false),
                    disaster_declaration_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    rescheduled_date = table.Column<DateOnly>(type: "date", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_agricultural_loan_facilities", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "ai_advisory_queries",
                columns: table => new
                {
                    query_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    officer_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    sanitized_query_text = table.Column<string>(type: "text", nullable: false),
                    advisory_response = table.Column<string>(type: "text", nullable: false),
                    citations_json = table.Column<string>(type: "text", nullable: false),
                    confidence_score = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false),
                    requires_maker_checker_review = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<long>(type: "bigint", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_advisory_queries", x => x.query_id);
                });

            migrationBuilder.CreateTable(
                name: "al_wadiah_accounts",
                columns: table => new
                {
                    account_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    safe_custody_contract_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_al_wadiah_accounts", x => x.account_id);
                });

            migrationBuilder.CreateTable(
                name: "atm_terminals",
                columns: table => new
                {
                    terminal_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    terminal_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    location = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    current_cash_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_capacity = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    last_replenished_ticks = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_atm_terminals", x => x.terminal_id);
                });

            migrationBuilder.CreateTable(
                name: "audit_journal_entries",
                columns: table => new
                {
                    sequence_number = table.Column<long>(type: "bigint", nullable: false),
                    timestamp_utc = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    event_category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    target_entity_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    target_entity_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    before_state_json = table.Column<string>(type: "text", nullable: true),
                    after_state_json = table.Column<string>(type: "text", nullable: true),
                    terminal_ip = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    previous_entry_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    current_entry_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_journal_entries", x => x.sequence_number);
                });

            migrationBuilder.CreateTable(
                name: "back_value_audit_journal_entries",
                columns: table => new
                {
                    entry_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    request_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    booking_date = table.Column<DateOnly>(type: "date", nullable: false),
                    value_date = table.Column<DateOnly>(type: "date", nullable: false),
                    days_variance = table.Column<int>(type: "integer", nullable: false),
                    target_account_or_gl = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    principal_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    retroactive_interest_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    direction = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    approval_time_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    audit_narration = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "bytea", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_back_value_audit_journal_entries", x => x.entry_id);
                });

            migrationBuilder.CreateTable(
                name: "back_value_transaction_requests",
                columns: table => new
                {
                    request_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    target_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    target_identifier = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    booking_date = table.Column<DateOnly>(type: "date", nullable: false),
                    value_date = table.Column<DateOnly>(type: "date", nullable: false),
                    days_variance = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    transaction_nature = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    regulatory_reference = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    checker_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    actioned_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    executed_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    retroactive_interest_calculated = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    retroactive_interest_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "bytea", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_back_value_transaction_requests", x => x.request_id);
                });

            migrationBuilder.CreateTable(
                name: "bank_global_parameters",
                columns: table => new
                {
                    bank_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    bank_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    base_currency_code = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    local_currency_code = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    chief_local_office_branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    weekly_holidays_csv = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    fiscal_year_start_month = table.Column<int>(type: "integer", nullable: false),
                    fiscal_year_start_day = table.Column<int>(type: "integer", nullable: false),
                    real_time_branch_settlement_enabled = table.Column<bool>(type: "boolean", nullable: false),
                    allow_alpha_customer_number = table.Column<bool>(type: "boolean", nullable: false),
                    max_external_account_number_length = table.Column<int>(type: "integer", nullable: false),
                    daily_spot_rate_list_details_json = table.Column<string>(type: "text", nullable: true),
                    last_updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_updated_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "bytea", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bank_global_parameters", x => x.bank_code);
                });

            migrationBuilder.CreateTable(
                name: "bank_guarantees",
                columns: table => new
                {
                    bank_guarantee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bg_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    guarantee_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    applicant_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    applicant_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    applicant_domicile = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    applicant_country = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    counter_guarantee_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    counter_guarantee_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    counter_guarantee_expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    beneficiary_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    beneficiary_address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    beneficiary_domicile = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    beneficiary_country = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    advising_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    swift_mt760_text = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    issuing_branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    exchange_rate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    guarantee_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    equivalent_bdt_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    outstanding_guarantee_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    encashed_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    cash_margin_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    operative_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    collateral_deposit_account = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    collateral_deposit_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    collateral_lien_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    active_deposit_lien_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    margin_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    commission_settlement_source = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    commission_nostro_account_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    commission_realization_mode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    commission_rate_per_quarter = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    commission_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_fee_payable_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    recognized_commission_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    deferred_commission_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    claim_period_days = table.Column<int>(type: "integer", nullable: false),
                    expiry_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    sanction_screening_passed = table.Column<bool>(type: "boolean", nullable: false),
                    sanction_screened_by = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    sanction_screened_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    sanction_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mis_sector_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    mis_purpose_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    user_defined_fields_json = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    last_amendment_mode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    amendment_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    claim_letter_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    claim_date = table.Column<DateOnly>(type: "date", nullable: true),
                    forced_loan_ref = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    cancellation_mode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    release_letter_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    original_returned = table.Column<bool>(type: "boolean", nullable: false),
                    cancelled_date = table.Column<DateOnly>(type: "date", nullable: true),
                    issuance_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    last_lifecycle_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bank_guarantees", x => x.bank_guarantee_id);
                });

            migrationBuilder.CreateTable(
                name: "beftn_batch_items",
                columns: table => new
                {
                    beftn_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    transaction_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    originating_routing = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    originating_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    destination_routing = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    destination_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    beneficiary_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    payment_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    submission_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    settlement_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    return_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    return_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_beftn_batch_items", x => x.beftn_item_id);
                });

            migrationBuilder.CreateTable(
                name: "bfiu_regulatory_reports",
                columns: table => new
                {
                    report_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    report_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    report_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ctr_items_json = table.Column<string>(type: "text", nullable: false),
                    str_alerts_json = table.Column<string>(type: "text", nullable: false),
                    generated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    generated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    goaml_payload = table.Column<string>(type: "text", nullable: true),
                    goaml_format = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bfiu_regulatory_reports", x => x.report_reference);
                });

            migrationBuilder.CreateTable(
                name: "bill_discounting_facilities",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    bill_reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    drawee_bank_routing = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    drawee_bank_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    bill_face_value_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    discount_rate_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    tenor_days = table.Column<int>(type: "integer", nullable: false),
                    upfront_discount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    net_disbursed_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    unearned_discount_balance_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    recognized_pnl_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    purchase_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bill_discounting_facilities", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "bills_for_collection",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BillNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CollectionType = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CustomerAccountNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CustomerCif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DrawerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DraweeName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DraweeBankName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DraweeBranchName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    InstrumentNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    InstrumentDate = table.Column<DateOnly>(type: "date", nullable: false),
                    bill_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ScheduleNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ScheduleDate = table.Column<DateOnly>(type: "date", nullable: true),
                    LodgedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    RealizationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    collection_commission = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    postage_charges = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    net_proceeds = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    DishonourReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LodgedByUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    VerifiedByCheckerUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bills_for_collection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "branch_operating_days",
                columns: table => new
                {
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    current_business_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    opened_at_ticks = table.Column<long>(type: "bigint", nullable: true),
                    closed_at_ticks = table.Column<long>(type: "bigint", nullable: true),
                    closed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_branch_operating_days", x => x.branch_code);
                });

            migrationBuilder.CreateTable(
                name: "branch_vaults",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    vault_custodian_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    joint_custodian_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    current_balance_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    insured_cash_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    denominations_json = table.Column<string>(type: "text", nullable: false),
                    is_vault_locked = table.Column<bool>(type: "boolean", nullable: false),
                    evening_banking_session_active = table.Column<bool>(type: "boolean", nullable: false),
                    evening_session_opened_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_modified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_branch_vaults", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "break_glass_emergency_sessions",
                columns: table => new
                {
                    session_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    requestor_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    target_role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    emergency_justification = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    first_approver_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    first_approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    second_approver_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    second_approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    session_expires_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    revoked_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    revocation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    revoked_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_break_glass_emergency_sessions", x => x.session_id);
                });

            migrationBuilder.CreateTable(
                name: "bulk_corporate_batches",
                columns: table => new
                {
                    batch_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    batch_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    corporate_debit_account = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    narration = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    value_date = table.Column<DateOnly>(type: "date", nullable: false),
                    total_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_records = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    authorized_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    executed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bulk_corporate_batches", x => x.batch_id);
                });

            migrationBuilder.CreateTable(
                name: "cfrc_reconciliation_batches",
                columns: table => new
                {
                    batch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    batch_date = table.Column<DateOnly>(type: "date", nullable: false),
                    nostro_account_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    total_inward_amount_json = table.Column<string>(type: "text", nullable: false),
                    total_outward_amount_json = table.Column<string>(type: "text", nullable: false),
                    total_discrepancy_amount_json = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    reconciliation_officer_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "bytea", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cfrc_reconciliation_batches", x => x.batch_id);
                });

            migrationBuilder.CreateTable(
                name: "cfrc_remittance_transactions",
                columns: table => new
                {
                    reference_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    channel = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    remittance_amount_json = table.Column<string>(type: "text", nullable: false),
                    exchange_rate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    equivalent_bdt_amount_json = table.Column<string>(type: "text", nullable: false),
                    government_incentive_amount_json = table.Column<string>(type: "text", nullable: false),
                    sender_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    sender_country = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    sender_bic_or_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    beneficiary_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    beneficiary_account_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    beneficiary_routing_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    beneficiary_bank_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    purpose_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    linked_lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    linked_exp_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    swift_mt103_text = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    test_key_used = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    is_test_key_verified = table.Column<bool>(type: "boolean", nullable: false),
                    sanction_screening_passed = table.Column<bool>(type: "boolean", nullable: false),
                    sanction_screened_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    sanction_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cfrc_maker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    cfrc_checker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    nostro_account_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    disbursed_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    settled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    branch_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "bytea", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cfrc_remittance_transactions", x => x.reference_number);
                });

            migrationBuilder.CreateTable(
                name: "chart_of_accounts",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    category = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    parent_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    level = table.Column<int>(type: "integer", nullable: false),
                    is_leaf = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_chart_of_accounts", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "cheque_books",
                columns: table => new
                {
                    book_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    prefix = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    start_leaf_number = table.Column<long>(type: "bigint", nullable: false),
                    end_leaf_number = table.Column<long>(type: "bigint", nullable: false),
                    total_leaves = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    requisition_date = table.Column<DateOnly>(type: "date", nullable: false),
                    delivered_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cheque_books", x => x.book_id);
                });

            migrationBuilder.CreateTable(
                name: "cheque_clearing_items",
                columns: table => new
                {
                    clearing_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    session_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    micr_line = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    presenting_bank_routing = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    drawee_bank_routing = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    beneficiary_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cheque_issue_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    presentation_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    return_reason = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    return_remarks = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    settlement_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cheque_clearing_items", x => x.clearing_item_id);
                });

            migrationBuilder.CreateTable(
                name: "cheque_dishonour_records",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChequeNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DrawerAccountNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DrawerCif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PresenterName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PresenterBankCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PresenterBranchCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cheque_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ValueType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    DishonourDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReturnReasonCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReturnReasonDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    MemoReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    dishonour_fee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_charge_debited = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IssuedByUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AuthorizedByCheckerUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NoticeStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LegalNoticeReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NoticeDispatchedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    NoticeServedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CureDeadlineDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsSection138SuitEligible = table.Column<bool>(type: "boolean", nullable: false),
                    SuitCaseNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SuitFilingDate = table.Column<DateOnly>(type: "date", nullable: true),
                    AdvocateName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cheque_dishonour_records", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "continuous_loan_facilities",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    category = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    linked_deposit_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    sanction_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    drawing_power_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    outstanding_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    regular_accrued_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    overdue_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    penal_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_charges_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_suspense_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    regular_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    penal_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    sanction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    last_renewal_date = table.Column<DateOnly>(type: "date", nullable: true),
                    renewal_count = table.Column<int>(type: "integer", nullable: false),
                    renewal_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    stock_margin_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    book_debts_margin_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    current_tod_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    current_tod_expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    current_tod_penal_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: true),
                    current_tod_approved_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    last_stock_statement_date = table.Column<DateOnly>(type: "date", nullable: true),
                    last_inspection_date = table.Column<DateOnly>(type: "date", nullable: true),
                    classification = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    days_past_due = table.Column<int>(type: "integer", nullable: false),
                    is_debit_restricted = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_continuous_loan_facilities", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "continuous_loan_godown_inspections",
                columns: table => new
                {
                    inspection_id = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    inspection_date = table.Column<DateOnly>(type: "date", nullable: false),
                    inspector_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    godown_location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    inspected_stock_value_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    stock_condition_description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    insurance_policy_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    insurance_company = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    insurance_expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    insurance_sum_insured_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_insurance_valid = table.Column<bool>(type: "boolean", nullable: false),
                    is_insurance_adequate = table.Column<bool>(type: "boolean", nullable: false),
                    insurable_capped_stock_value_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    inspection_result = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_continuous_loan_godown_inspections", x => x.inspection_id);
                });

            migrationBuilder.CreateTable(
                name: "continuous_loan_renewal_records",
                columns: table => new
                {
                    renewal_id = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    renewal_date = table.Column<DateOnly>(type: "date", nullable: false),
                    previous_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    new_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    previous_expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    new_expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    previous_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    new_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    sanction_advice_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_continuous_loan_renewal_records", x => x.renewal_id);
                });

            migrationBuilder.CreateTable(
                name: "continuous_loan_stock_statements",
                columns: table => new
                {
                    statement_id = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    statement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    as_of_period_date = table.Column<DateOnly>(type: "date", nullable: false),
                    raw_materials_value_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    work_in_progress_value_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    finished_goods_value_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_stock_value_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    creditors_for_goods_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    paid_stock_value_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    book_debts_under_90_days_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    book_debts_over_90_days_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    stock_margin_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    book_debts_margin_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    eligible_stock_dp_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    eligible_book_debts_dp_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_calculated_dp_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    submitted_by_borrower_rep = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    vetted_by_officer_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    vetted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_continuous_loan_stock_statements", x => x.statement_id);
                });

            migrationBuilder.CreateTable(
                name: "continuous_loan_tod_records",
                columns: table => new
                {
                    tod_id = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    sanctioned_tod_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    regular_limit_at_grant_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    effective_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    grant_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    tod_penal_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    approval_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    reason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_continuous_loan_tod_records", x => x.tod_id);
                });

            migrationBuilder.CreateTable(
                name: "corporate_customer_entities",
                columns: table => new
                {
                    cif_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    trade_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    legal_form = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    registration_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    incorporation_date = table.Column<DateOnly>(type: "date", nullable: false),
                    tax_identification_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    sector_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    authorized_capital_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    paid_up_capital_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    annual_turnover_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    employee_count = table.Column<int>(type: "integer", nullable: false),
                    corporate_group_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    stakeholders_json = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    activated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_corporate_customer_entities", x => x.cif_number);
                });

            migrationBuilder.CreateTable(
                name: "corporate_groups",
                columns: table => new
                {
                    group_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    group_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    parent_cif_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: ""),
                    member_cifs_json = table.Column<string>(type: "text", nullable: false),
                    member_details_json = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'[]'"),
                    beneficial_owners_json = table.Column<string>(type: "text", nullable: false, defaultValueSql: "'[]'"),
                    statutory_group_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_corporate_groups", x => x.group_id);
                });

            migrationBuilder.CreateTable(
                name: "crm_borrower_icrr_assessments",
                columns: table => new
                {
                    assessment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cif_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    borrower_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    industry_sector = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    financial_statement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    assessment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    leverage_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    liquidity_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    profitability_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    coverage_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    business_risk_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    management_risk_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    security_risk_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    icrr_rating_grade = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_board_approved = table.Column<bool>(type: "boolean", nullable: false),
                    board_resolution_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    board_resolution_date = table.Column<DateOnly>(type: "date", nullable: true),
                    board_mitigation_strategy = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    evaluated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    evaluated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_crm_borrower_icrr_assessments", x => x.assessment_id);
                });

            migrationBuilder.CreateTable(
                name: "crm_customer_risk_assessments",
                columns: table => new
                {
                    assessment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cif_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    onboarding_channel = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_border_or_high_risk_area = table.Column<bool>(type: "boolean", nullable: false),
                    is_pep = table.Column<bool>(type: "boolean", nullable: false),
                    is_influential_person_or_associate = table.Column<bool>(type: "boolean", nullable: false),
                    product_risk_score = table.Column<int>(type: "integer", nullable: false),
                    occupation_risk_score = table.Column<int>(type: "integer", nullable: false),
                    composite_risk_score = table.Column<int>(type: "integer", nullable: false),
                    risk_grade = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    is_edd_required = table.Column<bool>(type: "boolean", nullable: false),
                    assessment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    next_review_date = table.Column<DateOnly>(type: "date", nullable: false),
                    evaluated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    senior_mgmt_approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    senior_mgmt_approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    risk_assessment_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_crm_customer_risk_assessments", x => x.assessment_id);
                });

            migrationBuilder.CreateTable(
                name: "crm_fatca_compliance_profiles",
                columns: table => new
                {
                    profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cif_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    has_us_citizenship_or_green_card = table.Column<bool>(type: "boolean", nullable: false),
                    has_us_place_of_birth = table.Column<bool>(type: "boolean", nullable: false),
                    has_us_address = table.Column<bool>(type: "boolean", nullable: false),
                    has_us_phone_number = table.Column<bool>(type: "boolean", nullable: false),
                    has_standing_instructions_to_us_acc = table.Column<bool>(type: "boolean", nullable: false),
                    has_poa_granted_to_us_address = table.Column<bool>(type: "boolean", nullable: false),
                    has_in_care_of_or_hold_mail = table.Column<bool>(type: "boolean", nullable: false),
                    fatca_classification = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    us_tin = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    is_form_w9_submitted = table.Column<bool>(type: "boolean", nullable: false),
                    form_w9_submission_date = table.Column<DateOnly>(type: "date", nullable: true),
                    is_form_w8ben_submitted = table.Column<bool>(type: "boolean", nullable: false),
                    form_w8ben_submission_date = table.Column<DateOnly>(type: "date", nullable: true),
                    giin = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    is_subject_to_withholding_tax = table.Column<bool>(type: "boolean", nullable: false),
                    indicia_detected_date = table.Column<DateOnly>(type: "date", nullable: true),
                    cure_deadline_date = table.Column<DateOnly>(type: "date", nullable: true),
                    evaluated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    last_evaluated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_crm_fatca_compliance_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "crm_sanction_screening_records",
                columns: table => new
                {
                    screening_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cif_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    screened_full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    date_of_birth = table.Column<DateOnly>(type: "date", nullable: true),
                    nationality = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    watchlist_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    matched_entity_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    matched_entity_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    match_confidence_score = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    screening_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_hard_blocked = table.Column<bool>(type: "boolean", nullable: false),
                    investigated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    investigation_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    investigated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approved_by_compliance_head_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    screened_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_crm_sanction_screening_records", x => x.screening_id);
                });

            migrationBuilder.CreateTable(
                name: "customer_document_records",
                columns: table => new
                {
                    document_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    document_category = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    document_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    issuing_authority = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    is_verified = table.Column<bool>(type: "boolean", nullable: false),
                    verified_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    verified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    uploaded_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_mandatory_compliance_document = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    grace_period_days = table.Column<int>(type: "integer", nullable: false, defaultValue: 30),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_document_records", x => x.document_id);
                });

            migrationBuilder.CreateTable(
                name: "customer_security_broadcasts",
                columns: table => new
                {
                    broadcast_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    message_en = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    message_bn = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    channel = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    effective_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    effective_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    impression_count = table.Column<long>(type: "bigint", nullable: false),
                    published_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_security_broadcasts", x => x.broadcast_id);
                });

            migrationBuilder.CreateTable(
                name: "customer_transaction_profiles",
                columns: table => new
                {
                    cif_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    monthly_estimated_turnover = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_monthly_cash_deposit_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_monthly_cash_deposit_count = table.Column<int>(type: "integer", nullable: false),
                    max_monthly_cash_withdrawal_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_monthly_cash_withdrawal_count = table.Column<int>(type: "integer", nullable: false),
                    max_monthly_transfer_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_monthly_transfer_count = table.Column<int>(type: "integer", nullable: false),
                    max_monthly_adc_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_monthly_adc_count = table.Column<int>(type: "integer", nullable: false),
                    current_month_year = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    current_month_cash_deposit_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    current_month_cash_deposit_count = table.Column<int>(type: "integer", nullable: false),
                    current_month_cash_withdrawal_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    current_month_cash_withdrawal_count = table.Column<int>(type: "integer", nullable: false),
                    current_month_transfer_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    current_month_transfer_count = table.Column<int>(type: "integer", nullable: false),
                    current_month_adc_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    current_month_adc_count = table.Column<int>(type: "integer", nullable: false),
                    is_tp_breached = table.Column<bool>(type: "boolean", nullable: false),
                    max_variance_percentage = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    last_breach_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    last_assessed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_reviewed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    last_reviewed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_transaction_profiles", x => x.cif_number);
                });

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    cif_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    customer_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    date_of_birth = table.Column<DateOnly>(type: "date", nullable: false),
                    gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    father_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    mother_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    spouse_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    national_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    tax_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    present_address_json = table.Column<string>(type: "text", nullable: false),
                    permanent_address_json = table.Column<string>(type: "text", nullable: false),
                    mobile_number = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    email_address = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    sector_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    legal_guardian_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    corporate_group_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    risk_level = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    pep_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    sanction_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    fatca_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_ec_verified = table.Column<bool>(type: "boolean", nullable: false),
                    ec_verified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    transaction_profile_json = table.Column<string>(type: "text", nullable: true),
                    lifecycle_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    onboarding_audit_json = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.cif_number);
                });

            migrationBuilder.CreateTable(
                name: "daily_clean_cash_sheets",
                columns: table => new
                {
                    sheet_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    operating_date = table.Column<DateOnly>(type: "date", nullable: false),
                    opening_vault_cash = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    opening_teller_cash = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_cash_received = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_cash_paid = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    calculated_closing_cash = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    physical_closing_cash = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    cash_difference = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    proof_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    discrepancy_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    certified_by_head_cashier_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    approved_by_manager_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    certified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_daily_clean_cash_sheets", x => x.sheet_id);
                });

            migrationBuilder.CreateTable(
                name: "daily_eod_balancing_sheets",
                columns: table => new
                {
                    sheet_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    operating_date = table.Column<DateOnly>(type: "date", nullable: false),
                    total_gl_debits = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_gl_credits = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_vault_cash_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_teller_cash_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_clearing_settlement_debits = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_clearing_settlement_credits = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    clearing_suspense_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    proofing_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    discrepancy_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    approved_by_manager_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    proofed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_daily_eod_balancing_sheets", x => x.sheet_id);
                });

            migrationBuilder.CreateTable(
                name: "demand_loan_facilities",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    demand_loan_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    product_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    loan_reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    mis_economic_sector_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    mis_industry_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sanction_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    outstanding_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    regular_accrued_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    overdue_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    penal_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_charges_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_suspense_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    annual_interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    penal_interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    sanction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    disbursed_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    repayment_priority = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    capitalized_date = table.Column<DateOnly>(type: "date", nullable: true),
                    capitalization_approval_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_demand_loan_facilities", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "deposit_accounts",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    product_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    operating_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    balance_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    highest_credit_balance_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    hovering_charges_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    opened_date = table.Column<DateOnly>(type: "date", nullable: false),
                    last_customer_transaction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    dormant_date = table.Column<DateOnly>(type: "date", nullable: true),
                    has_tin = table.Column<bool>(type: "boolean", nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    reactivated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    reactivated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    annual_interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    accrued_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    last_interest_calculation_date = table.Column<DateOnly>(type: "date", nullable: true),
                    last_interest_capitalization_date = table.Column<DateOnly>(type: "date", nullable: true),
                    unclaimed_notices_served_count = table.Column<int>(type: "integer", nullable: false),
                    last_unclaimed_notice_date = table.Column<DateOnly>(type: "date", nullable: true),
                    reactivation_requested_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    reactivation_kyc_document_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    reactivation_requested_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_reactivation_pending = table.Column<bool>(type: "boolean", nullable: false),
                    total_active_hold_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    closed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    closed_auth_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    closed_date = table.Column<DateOnly>(type: "date", nullable: true),
                    closing_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_deposit_accounts", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "deposit_lien_facilities",
                columns: table => new
                {
                    lien_id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    deposit_account_id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    deposit_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    loan_account_id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    sanctioned_loan_limit_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    sanctioned_loan_limit_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    encumbered_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    encumbered_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    maximum_ltv_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    placed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    released_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    placed_by_officer_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    released_by_officer_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    reference_document = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    release_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_deposit_lien_facilities", x => x.lien_id);
                });

            migrationBuilder.CreateTable(
                name: "deposit_multiplication_accounts",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    initial_deposit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    multiplier_factor = table.Column<int>(type: "integer", nullable: false),
                    annual_interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    calculated_tenor_months = table.Column<int>(type: "integer", nullable: false),
                    maturity_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    open_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    is_closed = table.Column<bool>(type: "boolean", nullable: false),
                    closed_date = table.Column<DateOnly>(type: "date", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_deposit_multiplication_accounts", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "dispute_claims",
                columns: table => new
                {
                    claim_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    original_transaction_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    original_stan = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: false),
                    original_rrn = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    disputed_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    channel = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    dispute_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    rectification_voucher_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    resolved_by_officer_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    investigation_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    created_at_ticks = table.Column<long>(type: "bigint", nullable: false),
                    resolved_at_ticks = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dispute_claims", x => x.claim_id);
                });

            migrationBuilder.CreateTable(
                name: "dps_accounts",
                columns: table => new
                {
                    dps_account_id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    dps_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    linked_casa_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    monthly_installment_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    monthly_installment_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    tenor_years = table.Column<int>(type: "integer", nullable: false),
                    contracted_annual_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    premature_savings_penalty_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    debit_day_of_month = table.Column<int>(type: "integer", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    total_principal_paid_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_principal_paid_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    total_interest_accrued_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_interest_accrued_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    paid_installments_count = table.Column<int>(type: "integer", nullable: false),
                    consecutive_default_count = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    settlement_mode = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    is_lien_marked = table.Column<bool>(type: "boolean", nullable: false),
                    active_lien_facility_id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dps_accounts", x => x.dps_account_id);
                });

            migrationBuilder.CreateTable(
                name: "employee_training_certifications",
                columns: table => new
                {
                    certification_id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    employee_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    user_group = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    curriculum_type = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    training_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    score_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    passing_score_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    is_certified = table.Column<bool>(type: "boolean", nullable: false),
                    certification_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    certified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    certified_by_officer_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employee_training_certifications", x => x.certification_id);
                });

            migrationBuilder.CreateTable(
                name: "financial_vouchers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    voucher_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_sol = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    voucher_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    value_date = table.Column<DateOnly>(type: "date", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    voucher_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    audit_json = table.Column<string>(type: "text", nullable: false),
                    reversal_of_voucher_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_financial_vouchers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fixed_term_loan_facilities",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    purpose_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    sanction_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    disbursed_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    outstanding_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    regular_accrued_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    overdue_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    penal_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_charges_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_suspense_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    annual_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    min_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    max_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    penal_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    tenure_months = table.Column<int>(type: "integer", nullable: false),
                    moratorium_months = table.Column<int>(type: "integer", nullable: false),
                    moratorium_treatment = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    amortization_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    balloon_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    sanction_advice_reference = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    sanction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    borrower_acceptance_date = table.Column<DateOnly>(type: "date", nullable: true),
                    sanction_approved_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    repayment_casa_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    classification = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    days_past_due = table.Column<int>(type: "integer", nullable: false),
                    eligible_collateral_fsv_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    first_installment_due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fixed_term_loan_facilities", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "foreign_remittance_transactions",
                columns: table => new
                {
                    remittance_transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    remittance_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    sender_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    sender_country = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sender_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    beneficiary_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    beneficiary_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                    beneficiary_cif = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    foreign_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    foreign_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    exchange_rate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    converted_bdt_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    incentive_rate = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false),
                    incentive_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_disbursed_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    charge_party = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    swift_message_json = table.Column<string>(type: "text", nullable: true),
                    sanction_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    incentive_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    central_bank_claim_batch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purpose_of_remittance = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    quota_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    quota_limit_annual_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    quota_utilized_annual_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    disbursed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancellation_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_foreign_remittance_transactions", x => x.remittance_transaction_id);
                });

            migrationBuilder.CreateTable(
                name: "government_incentive_claim_batches",
                columns: table => new
                {
                    claim_batch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    claim_period = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    total_transaction_count = table.Column<int>(type: "integer", nullable: false),
                    total_claimed_incentive_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    prepared_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    batched_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    submitted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    reimbursed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    central_bank_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_government_incentive_claim_batches", x => x.claim_batch_id);
                });

            migrationBuilder.CreateTable(
                name: "inland_bills_purchased",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IbpReferenceNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CustomerAccountNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CustomerCif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DrawerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DraweeBankName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    InstrumentNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    face_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MarginRatePercent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    margin_retained = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountRateAnnualPercent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MaturityDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TenorDays = table.Column<int>(type: "integer", nullable: false),
                    discount_interest = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    documentation_fee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    disbursed_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    PurchasedByOfficerUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ApprovedByManagerUserId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ForcedLoanAccountNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    crystallized_overdue_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    CrystallizationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    PenaltyInterestRatePercent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inland_bills_purchased", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "inter_branch_payment_instruments",
                columns: table => new
                {
                    instrument_id = table.Column<Guid>(type: "uuid", nullable: false),
                    instrument_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    instrument_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    issuing_branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    payee_branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    beneficiary_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    beneficiary_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    remitter_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    cryptographic_test_key = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    is_sanction_screened = table.Column<bool>(type: "boolean", nullable: false),
                    contra_entry_posted = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    paid_date = table.Column<DateOnly>(type: "date", nullable: true),
                    paid_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    cancelled_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inter_branch_payment_instruments", x => x.instrument_id);
                });

            migrationBuilder.CreateTable(
                name: "linked_transaction_reversal_records",
                columns: table => new
                {
                    reversal_record_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    original_voucher_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    original_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    reversal_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    reversed_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    authorizer_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    reversed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    parent_reversal_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    linked_reversals_json = table.Column<string>(type: "text", nullable: false),
                    total_reversed_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    is_cascade_complete = table.Column<bool>(type: "boolean", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "bytea", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_linked_transaction_reversal_records", x => x.reversal_record_id);
                });

            migrationBuilder.CreateTable(
                name: "loan_accounts",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    facility_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sanction_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    drawing_power_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    outstanding_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    regular_accrued_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    overdue_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    penal_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_charges_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_suspense_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    is_cad_vetted = table.Column<bool>(type: "boolean", nullable: false),
                    cad_vetted_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    cad_vetted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    sanction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    disbursed_date = table.Column<DateOnly>(type: "date", nullable: true),
                    disbursed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    sanction_approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    disbursement_beneficiary_supplier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    classification_grade = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    days_past_due = table.Column<int>(type: "integer", nullable: false),
                    is_shariah_compliant = table.Column<bool>(type: "boolean", nullable: false),
                    eligible_collateral_fsv_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    required_general_provision_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    required_specific_provision_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    reschedule_count = table.Column<int>(type: "integer", nullable: false),
                    is_written_off = table.Column<bool>(type: "boolean", nullable: false),
                    loan_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    has_qualitative_judgment = table.Column<bool>(type: "boolean", nullable: false),
                    qualitative_judgment_grade = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    qualitative_judgment_reason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    rescheduled_from_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loan_accounts", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "loan_reschedule_records",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    reschedule_iteration = table.Column<int>(type: "integer", nullable: false),
                    down_payment_paid_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    required_down_payment_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    approval_authority = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    board_resolution_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    board_approval_date = table.Column<DateOnly>(type: "date", nullable: true),
                    interest_waiver_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    old_maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    new_maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    old_interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    new_interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loan_reschedule_records", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "loan_write_off_records",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    written_off_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    written_off_interest_suspense_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    maintained_specific_provision_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    legal_case_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    artha_rin_case_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    artha_rin_filing_date = table.Column<DateOnly>(type: "date", nullable: true),
                    board_resolution_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    board_approval_date = table.Column<DateOnly>(type: "date", nullable: false),
                    write_off_date = table.Column<DateOnly>(type: "date", nullable: false),
                    cumulative_recovered_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loan_write_off_records", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "master_export_lcs",
                columns: table => new
                {
                    master_lc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    contract_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    exporter_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    issuing_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    issuing_bank_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    buyer_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    buyer_country = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    total_amount_json = table.Column<string>(type: "text", nullable: false),
                    value_addition_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    cumulative_b2b_allocated_amount_json = table.Column<string>(type: "text", nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    latest_shipment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    replaced_contract_ref = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    job_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    erc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    is_erc_valid = table.Column<bool>(type: "boolean", nullable: false),
                    erc_expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    trade_license_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    is_trade_license_valid = table.Column<bool>(type: "boolean", nullable: false),
                    confirmation_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    confirming_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    is_transferable = table.Column<bool>(type: "boolean", nullable: false),
                    transferred_amount_json = table.Column<string>(type: "text", nullable: true),
                    central_bank_transfer_permit_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    transfer_commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    buyer_credit_rating = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    buyer_rating_agency = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    lien_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cumulative_pc_allocated_amount_json = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_master_export_lcs", x => x.master_lc_number);
                });

            migrationBuilder.CreateTable(
                name: "mtm_revaluation_batches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    revaluation_date = table.Column<DateOnly>(type: "date", nullable: false),
                    total_forward_deals_evaluated = table.Column<int>(type: "integer", nullable: false),
                    total_securities_evaluated = table.Column<int>(type: "integer", nullable: false),
                    total_unrealized_gains_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_unrealized_losses_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    executed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    executed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mtm_revaluation_batches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "mudaraba_investment_pools",
                columns: table => new
                {
                    pool_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pool_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    pool_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    total_deposit_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    mudarib_share_ratio = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    per_ratio = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    irr_ratio = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    weightages_json = table.Column<string>(type: "text", nullable: false),
                    accumulated_per_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accumulated_irr_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_distribution_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mudaraba_investment_pools", x => x.pool_id);
                });

            migrationBuilder.CreateTable(
                name: "multi_account_sweep_rules",
                columns: table => new
                {
                    rule_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    sweep_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    master_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    targets_json = table.Column<string>(type: "text", nullable: false),
                    threshold_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    min_sweep_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    allocation_strategy = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_multi_account_sweep_rules", x => x.rule_id);
                });

            migrationBuilder.CreateTable(
                name: "murabaha_financing_facilities",
                columns: table => new
                {
                    facility_id = table.Column<Guid>(type: "uuid", nullable: false),
                    facility_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    purchase_cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    profit_margin_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    repayment_tenor_months = table.Column<int>(type: "integer", nullable: false),
                    monthly_installment = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    outstanding_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    goods_description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    inspection_proof_reference = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    vendor_disbursement_order_json = table.Column<string>(type: "text", nullable: true),
                    disbursed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_murabaha_financing_facilities", x => x.facility_id);
                });

            migrationBuilder.CreateTable(
                name: "nostro_mirror_reconciliation_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    nostro_account_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    value_date = table.Column<DateOnly>(type: "date", nullable: false),
                    entry_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    local_book_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    local_book_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    statement_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    statement_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    match_rule = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    matched_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    matched_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    days_outstanding = table.Column<int>(type: "integer", nullable: false),
                    required_provision_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    required_provision_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nostro_mirror_reconciliation_items", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "payment_instrument_stock_books",
                columns: table => new
                {
                    book_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    instrument_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    prefix = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    start_leaf_number = table.Column<long>(type: "bigint", nullable: false),
                    end_leaf_number = table.Column<long>(type: "bigint", nullable: false),
                    total_leaves = table.Column<int>(type: "integer", nullable: false),
                    issued_leaves_count = table.Column<int>(type: "integer", nullable: false),
                    next_available_leaf_number = table.Column<long>(type: "bigint", nullable: false),
                    custodian_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    allocated_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    allocated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_instrument_stock_books", x => x.book_id);
                });

            migrationBuilder.CreateTable(
                name: "payment_instruments",
                columns: table => new
                {
                    instrument_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    instrument_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    instrument_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    issuing_branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    drawee_branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    payee_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    remitter_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    remitter_account_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    is_walk_in_customer = table.Column<bool>(type: "boolean", nullable: false),
                    walk_in_nid = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    walk_in_photo_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    walk_in_mobile = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    transaction_purpose = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    commission_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    issued_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    authorized_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    dd_test_key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    drawing_advice_transmitted = table.Column<bool>(type: "boolean", nullable: false),
                    paid_date = table.Column<DateOnly>(type: "date", nullable: true),
                    paid_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    paid_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    cancelled_date = table.Column<DateOnly>(type: "date", nullable: true),
                    cancelled_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    cancellation_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cancellation_fee_deducted = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    police_gd_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    indemnity_bond_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    duplicate_of_instrument_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_instruments", x => x.instrument_id);
                });

            migrationBuilder.CreateTable(
                name: "qualitative_judgment_records",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    original_classification = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    overridden_classification = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    reason = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    justification_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    inspector_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    revoked_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    revocation_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_qualitative_judgment_records", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "quard_financing_facilities",
                columns: table => new
                {
                    facility_id = table.Column<Guid>(type: "uuid", nullable: false),
                    facility_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    principal_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    actual_administrative_fee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    profit_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    outstanding_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tenor_months = table.Column<int>(type: "integer", nullable: false),
                    is_settled = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quard_financing_facilities", x => x.facility_id);
                });

            migrationBuilder.CreateTable(
                name: "quard_loan_facilities",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    quard_type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    sanction_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    disbursed_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    outstanding_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    profit_rate = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    actual_administrative_fee_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    paid_administrative_fee_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_tawidh_charity_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    paid_tawidh_charity_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tenure_months = table.Column<int>(type: "integer", nullable: false),
                    remaining_tenor_months = table.Column<int>(type: "integer", nullable: false),
                    monthly_installment_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    sanction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    first_installment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    repayment_source_account = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    collateral_quard_type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    lien_deposit_account = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    lien_deposit_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    lien_deposit_maturity_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    lien_margin_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    property_address = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    property_market_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    property_forced_sale_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    property_valuation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    property_surveyor_firm = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    property_deed_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    property_khatian_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    pf_employer_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    pf_membership_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    pf_vested_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    pf_lien_confirmation_ref = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    bf_fund_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    bf_membership_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    bf_entitled_benefit_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    qaca_linked_account = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    qaca_overdraft_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    purpose_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    mis_sector_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    days_past_due = table.Column<int>(type: "integer", nullable: false),
                    classification_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    required_provision_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quard_loan_facilities", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "reconciliation_aging_items",
                columns: table => new
                {
                    aging_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    channel_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    trace_reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    originating_branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    responding_branch_or_counterparty = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    transaction_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    transaction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    last_assessment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    age_in_days = table.Column<int>(type: "integer", nullable: false),
                    aging_bucket = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    required_provision_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    required_provision_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_resolved = table.Column<bool>(type: "boolean", nullable: false),
                    resolved_date = table.Column<DateOnly>(type: "date", nullable: true),
                    resolution_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reconciliation_aging_items", x => x.aging_item_id);
                });

            migrationBuilder.CreateTable(
                name: "regulatory_knowledge_documents",
                columns: table => new
                {
                    document_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    circular_no = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    module_reference = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    tags_json = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_regulatory_knowledge_documents", x => x.document_id);
                });

            migrationBuilder.CreateTable(
                name: "remittance_cash_incentives",
                columns: table => new
                {
                    incentive_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    remittance_reference_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    exchange_house_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    remitter_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    remitter_country = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    beneficiary_account_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    beneficiary_cif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    remittance_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    incentive_rate = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false),
                    incentive_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_disbursed_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    disbursing_branch_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    disbursed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    disbursed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    claim_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    claim_batch_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    claim_submitted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    reimbursed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    central_bank_voucher_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_remittance_cash_incentives", x => x.incentive_id);
                });

            migrationBuilder.CreateTable(
                name: "remittance_instruments",
                columns: table => new
                {
                    remittance_instrument_id = table.Column<Guid>(type: "uuid", nullable: false),
                    instrument_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    instrument_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    purchaser_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    walk_in_details_json = table.Column<string>(type: "text", nullable: true),
                    beneficiary_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_payable_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    issue_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    liquidated_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    liquidated_branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    stop_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    stop_revocation_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    cancellation_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    duplicate_instrument_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    indemnity_bond_ref = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_remittance_instruments", x => x.remittance_instrument_id);
                });

            migrationBuilder.CreateTable(
                name: "remittance_stop_payment_journals",
                columns: table => new
                {
                    journal_id = table.Column<Guid>(type: "uuid", nullable: false),
                    instrument_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    instrument_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    action_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    authorized_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    action_date_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    indemnity_bond_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_remittance_stop_payment_journals", x => x.journal_id);
                });

            migrationBuilder.CreateTable(
                name: "rtgs_transactions",
                columns: table => new
                {
                    rtgs_transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    end_to_end_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    message_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    debtor_agent_routing = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    debtor_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    creditor_agent_routing = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    creditor_account = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    creditor_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    remittance_info = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    bangladesh_bank_ref = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    rejection_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    initiated_at_ticks = table.Column<long>(type: "bigint", nullable: false),
                    settled_at_ticks = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rtgs_transactions", x => x.rtgs_transaction_id);
                });

            migrationBuilder.CreateTable(
                name: "security_deposit_receipts",
                columns: table => new
                {
                    sdr_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sdr_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    purchaser_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    walk_in_details_json = table.Column<string>(type: "text", nullable: true),
                    tender_rfp_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    beneficiary_authority = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_payable_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    release_letter_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    forfeiture_claim_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    settled_date = table.Column<DateOnly>(type: "date", nullable: true),
                    stop_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    stop_revocation_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    duplicate_sdr_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    indemnity_bond_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_security_deposit_receipts", x => x.sdr_id);
                });

            migrationBuilder.CreateTable(
                name: "security_stationery_inventory",
                columns: table => new
                {
                    stationery_id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    instrument_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    book_prefix = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    start_leaf = table.Column<long>(type: "bigint", nullable: false),
                    end_leaf = table.Column<long>(type: "bigint", nullable: false),
                    current_leaf = table.Column<long>(type: "bigint", nullable: false),
                    manager_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    custodian_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_security_stationery_inventory", x => x.stationery_id);
                });

            migrationBuilder.CreateTable(
                name: "settlement_reconciliation_batches",
                columns: table => new
                {
                    batch_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reconciliation_date = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    channel = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    total_core_tx = table.Column<int>(type: "integer", nullable: false),
                    total_switch_tx = table.Column<int>(type: "integer", nullable: false),
                    total_network_tx = table.Column<int>(type: "integer", nullable: false),
                    matched_count = table.Column<int>(type: "integer", nullable: false),
                    mismatched_count = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    unmatched_items_json = table.Column<string>(type: "text", nullable: false),
                    executed_at_ticks = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_settlement_reconciliation_batches", x => x.batch_id);
                });

            migrationBuilder.CreateTable(
                name: "shariah_tawidh_charity_funds",
                columns: table => new
                {
                    record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    facility_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    overdue_penalty_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    approved_social_welfare_cause = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    disbursed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    disbursed_by_officer_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_shariah_tawidh_charity_funds", x => x.record_id);
                });

            migrationBuilder.CreateTable(
                name: "specimen_signatures",
                columns: table => new
                {
                    signature_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    signatory_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    designation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    national_id_or_passport = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    signature_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    encrypted_payload_base64 = table.Column<string>(type: "text", nullable: false),
                    integrity_checksum_sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    signature_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    workstation_ip = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revoked_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    revocation_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_specimen_signatures", x => x.signature_id);
                });

            migrationBuilder.CreateTable(
                name: "standing_instructions",
                columns: table => new
                {
                    instruction_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    source_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    target_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    frequency = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    transfer_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    transfer_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    execution_fee_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    execution_fee_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    specific_day_of_month = table.Column<int>(type: "integer", nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    next_execution_date = table.Column<DateOnly>(type: "date", nullable: false),
                    last_execution_date = table.Column<DateOnly>(type: "date", nullable: true),
                    consecutive_failure_count = table.Column<int>(type: "integer", nullable: false),
                    max_retry_failures = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    pause_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    resume_date = table.Column<DateOnly>(type: "date", nullable: true),
                    is_temporary_hold_active = table.Column<bool>(type: "boolean", nullable: false),
                    hold_until_date = table.Column<DateOnly>(type: "date", nullable: true),
                    hold_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    hold_reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    narrative = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_standing_instructions", x => x.instruction_id);
                });

            migrationBuilder.CreateTable(
                name: "statutory_certificate_issuances",
                columns: table => new
                {
                    certificate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    certificate_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    account_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    certificate_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    issued_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    issued_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fee_charged_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    fee_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    vat_charged_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    details_json = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statutory_certificate_issuances", x => x.certificate_id);
                });

            migrationBuilder.CreateTable(
                name: "statutory_report_archives",
                columns: table => new
                {
                    archive_id = table.Column<Guid>(type: "uuid", nullable: false),
                    report_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reporting_cutoff_date = table.Column<DateOnly>(type: "date", nullable: false),
                    branch_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    generation_timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    generated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    export_format = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    content_hash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    serialized_payload = table.Column<string>(type: "text", nullable: false),
                    record_count = table.Column<int>(type: "integer", nullable: false),
                    is_submitted = table.Column<bool>(type: "boolean", nullable: false),
                    submission_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    submission_timestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statutory_report_archives", x => x.archive_id);
                });

            migrationBuilder.CreateTable(
                name: "statutory_reserve_assessments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    assessment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    banking_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    tdtl_base_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    required_crr_daily_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    required_crr_biweekly_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    maintained_crr_cash_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    required_slr_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    maintained_slr_assets_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    evaluated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    evaluated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statutory_reserve_assessments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sweep_account_rules",
                columns: table => new
                {
                    rule_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    primary_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    secondary_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    upper_threshold_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    upper_threshold_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    lower_threshold_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    lower_threshold_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    min_sweep_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    min_sweep_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sweep_account_rules", x => x.rule_id);
                });

            migrationBuilder.CreateTable(
                name: "system_user_manual_topics",
                columns: table => new
                {
                    topic_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    module_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    module_title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    topic_title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    summary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    step_by_step_guide_markdown = table.Column<string>(type: "text", nullable: false),
                    regulatory_clauses = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    invariants_enforced = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_user_manual_topics", x => x.topic_id);
                });

            migrationBuilder.CreateTable(
                name: "system_user_profiles",
                columns: table => new
                {
                    user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    employee_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    user_group = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    assigned_roles_json = table.Column<string>(type: "text", nullable: false),
                    password_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    must_change_password_on_next_login = table.Column<bool>(type: "boolean", nullable: false),
                    password_last_changed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    password_expiry_days = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    active_session_token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    last_login_workstation_ip = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    last_login_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    previous_successful_login_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    previous_successful_login_ip = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    previous_failed_login_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    previous_failed_login_ip = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    consecutive_failed_login_attempts = table.Column<int>(type: "integer", nullable: false),
                    password_history_json = table.Column<string>(type: "text", nullable: false),
                    doa_limits_json = table.Column<string>(type: "text", nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_user_profiles", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "tbml_alert_records",
                columns: table => new
                {
                    alert_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reference_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    alert_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    details = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    is_escalated_to_camlco = table.Column<bool>(type: "boolean", nullable: false),
                    str_sar_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    escalation_level = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    investigated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    investigated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    investigation_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    reviewed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    reviewed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    review_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbml_alert_records", x => x.alert_id);
                });

            migrationBuilder.CreateTable(
                name: "tbml_price_benchmarks",
                columns: table => new
                {
                    benchmark_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hs_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    item_description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    unit_of_measure = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    benchmark_price_min = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    benchmark_price_max = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tolerance_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: false),
                    source_reference = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbml_price_benchmarks", x => x.benchmark_id);
                });

            migrationBuilder.CreateTable(
                name: "tbml_semantic_assessments",
                columns: table => new
                {
                    assessment_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    lc_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    goods_description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    declared_unit_price = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    benchmark_unit_price = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    unit_price_variance_percentage = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    dual_use_risk_identified = table.Column<bool>(type: "boolean", nullable: false),
                    sanctioned_route_risk_identified = table.Column<bool>(type: "boolean", nullable: false),
                    recommendation = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    anomaly_risk_score = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false),
                    rationale = table.Column<string>(type: "text", nullable: false),
                    requires_maker_checker_review = table.Column<bool>(type: "boolean", nullable: false),
                    evaluated_at_utc = table.Column<long>(type: "bigint", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbml_semantic_assessments", x => x.assessment_id);
                });

            migrationBuilder.CreateTable(
                name: "telegraphic_transfers",
                columns: table => new
                {
                    tt_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    tt_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    issuing_branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    drawee_branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    payee_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    payee_account_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    remitter_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    remitter_account_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    transaction_purpose = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    commission_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    message_charge_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tt_test_key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    sanction_screening_passed = table.Column<bool>(type: "boolean", nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    advice_transmitted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    advice_transmitted_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    telephonically_verified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    telephonic_verified_by_officer = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    telephonic_contact_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    telephonic_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    responded_date = table.Column<DateOnly>(type: "date", nullable: true),
                    responding_advice_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    responding_officer_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    responding_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    destination_account_or_sundry_gl = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    cancelled_date = table.Column<DateOnly>(type: "date", nullable: true),
                    cancelled_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    cancellation_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_telegraphic_transfers", x => x.tt_id);
                });

            migrationBuilder.CreateTable(
                name: "teller_drawers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    cashier_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    operating_date = table.Column<DateOnly>(type: "date", nullable: false),
                    cashier_posting_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    cash_holding_limit_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    current_balance_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    denominations_json = table.Column<string>(type: "text", nullable: false),
                    drawer_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    opening_supervisor_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    closing_manager_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    discrepancy_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teller_drawers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "temporary_authority_delegations",
                columns: table => new
                {
                    delegation_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    delegator_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    delegatee_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    delegated_role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    effective_from_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    effective_to_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    delegation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    approved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    revoked_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    revocation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    revoked_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_temporary_authority_delegations", x => x.delegation_id);
                });

            migrationBuilder.CreateTable(
                name: "term_deposit_contracts",
                columns: table => new
                {
                    contract_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fdr_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    operative_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    principal_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    principal_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    tenor_months = table.Column<int>(type: "integer", nullable: false),
                    annual_interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    maturity_instruction = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    accrued_provision_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    accrued_provision_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    last_interest_calc_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_lien_marked = table.Column<bool>(type: "boolean", nullable: false),
                    lien_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    lien_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    lien_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    closure_date = table.Column<DateOnly>(type: "date", nullable: true),
                    paid_interest_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    paid_interest_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    withholding_tax_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    withholding_tax_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    penal_interest_markdown = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_term_deposit_contracts", x => x.contract_id);
                });

            migrationBuilder.CreateTable(
                name: "trade_advance_import_payments",
                columns: table => new
                {
                    advance_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    applicant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    beneficiary_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    beneficiary_address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    beneficiary_country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    beneficiary_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    proforma_invoice_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    remittance_amount_json = table.Column<string>(type: "text", nullable: false),
                    remittance_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    bb_approval_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tagged_boe_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    boe_tagged_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_advance_import_payments", x => x.advance_reference);
                });

            migrationBuilder.CreateTable(
                name: "trade_b2b_lcs",
                columns: table => new
                {
                    b2b_lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    master_lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    is_local_b2b = table.Column<bool>(type: "boolean", nullable: false),
                    pi_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    pi_date = table.Column<DateOnly>(type: "date", nullable: false),
                    mi_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    buyer_seller_info = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    supplier_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    supplier_country = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    advising_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    advising_bank_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    advise_through_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    lcaf_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    imp_form_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    insurance_cover_note = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    insurance_company_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    requires_psi = table.Column<bool>(type: "boolean", nullable: false),
                    psi_company_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    port_of_loading = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    port_of_discharge = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    partial_shipment_allowed = table.Column<bool>(type: "boolean", nullable: false),
                    transshipment_allowed = table.Column<bool>(type: "boolean", nullable: false),
                    incoterm = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    confirmation_instruction = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    payment_instruction = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    tenor_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    usance_days = table.Column<int>(type: "integer", nullable: false),
                    draft_bill_tenor_days = table.Column<int>(type: "integer", nullable: false),
                    tolerance_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    amount_json = table.Column<string>(type: "text", nullable: false),
                    cash_margin_amount_json = table.Column<string>(type: "text", nullable: false),
                    customer_facility_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    charge_tier = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    commission_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    service_buying_commission = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    discount_clause = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    bb_approval_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    shipment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    goods_description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    hs_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    standard_clauses_text = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    special_instructions = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    swift_mt700_text = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    operative_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    branch_code = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    issuance_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    closure_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    issued_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    closed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_b2b_lcs", x => x.b2b_lc_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_common_clauses",
                columns: table => new
                {
                    clause_id = table.Column<Guid>(type: "uuid", nullable: false),
                    clause_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    full_clause_text = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_common_clauses", x => x.clause_id);
                });

            migrationBuilder.CreateTable(
                name: "trade_customs_bills_of_entry",
                columns: table => new
                {
                    bill_of_entry_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    customs_office_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    customs_office_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    bill_of_entry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    bill_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    hs_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    item_description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    declared_quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    declared_value_json = table.Column<string>(type: "text", nullable: false),
                    crf_value_json = table.Column<string>(type: "text", nullable: false),
                    commercial_invoice_value_json = table.Column<string>(type: "text", nullable: false),
                    deviation_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    is_reported_to_central_bank = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    verified_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    verified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_customs_bills_of_entry", x => x.bill_of_entry_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_documentary_credits",
                columns: table => new
                {
                    lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    customer_deposit_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    lc_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    applicant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    beneficiary_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    beneficiary_address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    beneficiary_country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    advising_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    advising_bank_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    amount_json = table.Column<string>(type: "text", nullable: false),
                    cash_margin_json = table.Column<string>(type: "text", nullable: false),
                    tolerance_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    issue_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expiry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expiry_place = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    latest_shipment_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    port_of_loading = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    port_of_discharge = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    goods_description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    hs_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    incoterm = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    irc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_irc_valid = table.Column<bool>(type: "boolean", nullable: false),
                    is_cib_defaulter = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    mt700_message_json = table.Column<string>(type: "text", nullable: true),
                    tbml_result_json = table.Column<string>(type: "text", nullable: true),
                    master_lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    master_lc_amount_json = table.Column<string>(type: "text", nullable: true),
                    master_lc_shipment_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    master_lc_expiry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    edf_refinanced = table.Column<bool>(type: "boolean", nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    lca_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    imp_form_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    insurance_cover_note_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    insurance_company_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    insurance_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    insurance_premium_amount_json = table.Column<string>(type: "text", nullable: true),
                    requires_psi = table.Column<bool>(type: "boolean", nullable: false),
                    psi_company_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    proforma_invoice_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    proforma_invoice_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    total_utilized_amount_json = table.Column<string>(type: "text", nullable: false),
                    cancellation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cancelled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancelled_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_documentary_credits", x => x.lc_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_exp_regulatory_trackings",
                columns: table => new
                {
                    exp_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    export_lc_or_contract_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    exporter_customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    destination_country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    invoice_amount_json = table.Column<string>(type: "text", nullable: false),
                    realized_amount_json = table.Column<string>(type: "text", nullable: false),
                    shipment_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    realization_deadline_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fully_realized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    phase = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reported_to_bangladesh_bank = table.Column<bool>(type: "boolean", nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    commodity_description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    port_of_shipment = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    port_of_destination = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    unit_of_measurement = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    certified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    certifier_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    customs_shipping_bill_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    customs_endorsement_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    bill_of_lading_or_airway_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    carrier_vessel_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    shipped_gross_invoice_value_json = table.Column<string>(type: "text", nullable: true),
                    endorsed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    endorser_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    linked_prc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_exp_regulatory_trackings", x => x.exp_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_export_bills",
                columns: table => new
                {
                    bill_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    bill_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    master_lc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    job_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    exp_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    exporter_customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    exporter_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    bill_amount_json = table.Column<string>(type: "text", nullable: false),
                    purchase_amount_json = table.Column<string>(type: "text", nullable: false),
                    margin_held_json = table.Column<string>(type: "text", nullable: false),
                    shipped_on_board_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    invoice_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    invoice_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    airway_or_bl_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    carrier_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    vessel_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    documents_count = table.Column<int>(type: "integer", nullable: false),
                    tenor_days = table.Column<int>(type: "integer", nullable: false),
                    maturity_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    drawee_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    drawee_bank_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    realized_amount_json = table.Column<string>(type: "text", nullable: false),
                    realized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    accepted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    discounted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    discount_rate_annual = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    forced_loan_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    lodged_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_export_bills", x => x.bill_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_export_proceeds_distributions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    realization_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    nostro_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    bill_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    exp_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    master_lc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    prc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    gross_proceeds_fc_json = table.Column<string>(type: "text", nullable: false),
                    exchange_rate = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    gross_proceeds_bdt_json = table.Column<string>(type: "text", nullable: false),
                    tier1_foreign_agent_commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tier2_local_agent_commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tier3_btb_sundry_retention_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tier4_loan_liquidation_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tier5_ait_tax_deducted_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tier6_erq_retention_fc_json = table.Column<string>(type: "text", nullable: false),
                    tier6_erq_retention_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tier7_net_credited_casa_bdt_json = table.Column<string>(type: "text", nullable: false),
                    exporter_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    executed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    executed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_export_proceeds_distributions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "trade_import_bills",
                columns: table => new
                {
                    bill_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    doc_received_serial = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    bl_awb_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    carrier_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    vessel_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    shipped_on_board_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    invoice_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    bill_amount_json = table.Column<string>(type: "text", nullable: false),
                    bill_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    maturity_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    payment_term = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    presenting_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    lodged_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    discrepancies = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    refusal_notice_sent_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    refusal_mt734_json = table.Column<string>(type: "text", nullable: true),
                    applicant_waiver_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    accepted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    accepted_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    proportionate_margin_released_json = table.Column<string>(type: "text", nullable: true),
                    retired_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    retired_by_payment_method = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    tagged_post_import_loan_acc = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_import_bills", x => x.bill_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_inward_collections",
                columns: table => new
                {
                    collection_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    remitting_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    remitting_bank_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    drawee_cif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    drawee_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    drawer_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    drawer_country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    collection_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    bill_amount_json = table.Column<string>(type: "text", nullable: false),
                    lodged_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenor_days = table.Column<int>(type: "integer", nullable: false),
                    maturity_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    accepted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    accepted_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    paid_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    payment_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    protest_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_inward_collections", x => x.collection_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_packing_credit_facilities",
                columns: table => new
                {
                    account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    master_lc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    job_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    exp_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    exporter_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    exporter_customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sanction_limit_json = table.Column<string>(type: "text", nullable: false),
                    disbursed_amount_json = table.Column<string>(type: "text", nullable: false),
                    outstanding_principal_json = table.Column<string>(type: "text", nullable: false),
                    accrued_interest_json = table.Column<string>(type: "text", nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    penal_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    booking_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenor_days = table.Column<int>(type: "integer", nullable: false),
                    maturity_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fully_settled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    forced_loan_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_packing_credit_facilities", x => x.account_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_post_import_loans",
                columns: table => new
                {
                    loan_account_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    bill_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    loan_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    sanctioned_amount_json = table.Column<string>(type: "text", nullable: false),
                    outstanding_principal_json = table.Column<string>(type: "text", nullable: false),
                    accrued_interest_json = table.Column<string>(type: "text", nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    disbursement_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    maturity_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    tenor_days = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    disbursed_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    fully_liquidated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_post_import_loans", x => x.loan_account_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_proceeds_realization_certificates",
                columns: table => new
                {
                    prc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    issue_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    exporter_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    exporter_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    erc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    master_lc_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    job_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    exp_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    bill_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    realized_foreign_amount_json = table.Column<string>(type: "text", nullable: false),
                    applied_exchange_rate = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    equivalent_bdt_amount_json = table.Column<string>(type: "text", nullable: false),
                    foreign_agent_commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    local_agent_commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    btb_sundry_retention_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    loan_liquidation_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ait_tax_deducted_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    net_credited_to_erq_fc_amount_json = table.Column<string>(type: "text", nullable: false),
                    net_credited_to_casa_bdt_amount_json = table.Column<string>(type: "text", nullable: false),
                    cash_subsidy_eligibility_deadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_cash_subsidy_claimed = table.Column<bool>(type: "boolean", nullable: false),
                    cash_subsidy_claimed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cash_subsidy_claim_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    triplicate_reported_to_bangladesh_bank = table.Column<bool>(type: "boolean", nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    issuer_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_proceeds_realization_certificates", x => x.prc_number);
                });

            migrationBuilder.CreateTable(
                name: "trade_shipping_guarantees",
                columns: table => new
                {
                    sg_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    customer_deposit_account_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    applicant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    carrier_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    vessel_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    port_of_discharge = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    guarantee_amount_json = table.Column<string>(type: "text", nullable: false),
                    cash_margin_json = table.Column<string>(type: "text", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    surrendered_original_bl_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    original_bl_surrendered_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_shipping_guarantees", x => x.sg_reference);
                });

            migrationBuilder.CreateTable(
                name: "trade_transaction_profiles",
                columns: table => new
                {
                    ttp_id = table.Column<Guid>(type: "uuid", nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    approved_annual_import_volume_json = table.Column<string>(type: "text", nullable: false),
                    approved_annual_export_volume_json = table.Column<string>(type: "text", nullable: false),
                    cumulative_ytd_import_volume_json = table.Column<string>(type: "text", nullable: false),
                    cumulative_ytd_export_volume_json = table.Column<string>(type: "text", nullable: false),
                    permitted_countries_csv = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    permitted_hs_prefixes_csv = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    risk_category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    max_single_transaction_limit_json = table.Column<string>(type: "text", nullable: true),
                    composite_risk_score = table.Column<int>(type: "integer", nullable: false),
                    effective_from_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    last_updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_transaction_profiles", x => x.ttp_id);
                });

            migrationBuilder.CreateTable(
                name: "training_simulation_sessions",
                columns: table => new
                {
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    trainee_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    trainee_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    scenario_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    start_time_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    end_time_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    score_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    current_step_number = table.Column<int>(type: "integer", nullable: false),
                    total_steps = table.Column<int>(type: "integer", nullable: false),
                    completed_steps_json = table.Column<string>(type: "text", nullable: false),
                    simulation_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_training_simulation_sessions", x => x.session_id);
                });

            migrationBuilder.CreateTable(
                name: "transaction_anomalies",
                columns: table => new
                {
                    anomaly_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    account_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cif_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    transaction_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    anomaly_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    transaction_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    rule_description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    detected_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    investigated_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    investigation_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    resolved_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transaction_anomalies", x => x.anomaly_id);
                });

            migrationBuilder.CreateTable(
                name: "transaction_doa_overrides",
                columns: table => new
                {
                    override_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    account_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    initiator_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    transaction_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    transaction_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    user_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    supervisor_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    supervisor_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transaction_doa_overrides", x => x.override_id);
                });

            migrationBuilder.CreateTable(
                name: "treasury_deals",
                columns: table => new
                {
                    deal_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    deal_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    counterparty_bank_bic = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    counterparty_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    primary_amount_json = table.Column<string>(type: "text", nullable: false),
                    secondary_amount_json = table.Column<string>(type: "text", nullable: false),
                    exchange_rate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    interest_rate = table.Column<decimal>(type: "numeric(7,4)", precision: 7, scale: 4, nullable: false),
                    deal_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    value_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    settlement_voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    security_isin = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    front_office_dealer_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    mid_office_risk_officer_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    mid_office_verified_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    back_office_settlement_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    settled_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treasury_deals", x => x.deal_reference);
                });

            migrationBuilder.CreateTable(
                name: "treasury_limit_profiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    limit_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    identifier = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sanctioned_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    utilized_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    approved_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treasury_limit_profiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "treasury_securities",
                columns: table => new
                {
                    security_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    security_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    security_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    classification = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    face_value_json = table.Column<string>(type: "text", nullable: false),
                    book_value_json = table.Column<string>(type: "text", nullable: false),
                    market_value_json = table.Column<string>(type: "text", nullable: false),
                    coupon_rate = table.Column<decimal>(type: "numeric(7,4)", precision: 7, scale: 4, nullable: false),
                    purchase_yield = table.Column<decimal>(type: "numeric(7,4)", precision: 7, scale: 4, nullable: false),
                    current_market_yield = table.Column<decimal>(type: "numeric(7,4)", precision: 7, scale: 4, nullable: false),
                    clean_price = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: false),
                    issue_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    maturity_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_mtm_valuation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    unrealized_mtm_gain_loss_json = table.Column<string>(type: "text", nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treasury_securities", x => x.security_id);
                });

            migrationBuilder.CreateTable(
                name: "unclaimed_deposit_items",
                columns: table => new
                {
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    customer_cif = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    customer_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    account_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    current_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    last_transaction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    inoperative_days = table.Column<int>(type: "integer", nullable: false),
                    unclaimed_years = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    notice_issued_date = table.Column<DateOnly>(type: "date", nullable: true),
                    notice_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    notice_expiration_date = table.Column<DateOnly>(type: "date", nullable: true),
                    transfer_schedule_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    remitted_to_central_bank_date = table.Column<DateOnly>(type: "date", nullable: true),
                    central_bank_receipt_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    reclaimed_date = table.Column<DateOnly>(type: "date", nullable: true),
                    reclaimed_by_authorized_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    reclaim_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unclaimed_deposit_items", x => x.item_id);
                });

            migrationBuilder.CreateTable(
                name: "user_active_sessions",
                columns: table => new
                {
                    session_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    terminal_ip = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    app_server_ip = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    login_time_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_activity_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    termination_reason = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    termination_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    terminated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "bytea", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_active_sessions", x => x.session_id);
                });

            migrationBuilder.CreateTable(
                name: "user_doa_profiles",
                columns: table => new
                {
                    profile_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    role_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    max_local_debit_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_local_credit_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_inter_branch_debit_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_inter_branch_credit_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    max_gl_adjustment_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    assigned_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    assigned_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_doa_profiles", x => x.profile_id);
                });

            migrationBuilder.CreateTable(
                name: "user_password_credentials",
                columns: table => new
                {
                    user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    salt = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    last_changed_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_first_login_pending_change = table.Column<bool>(type: "boolean", nullable: false),
                    failed_attempt_count = table.Column<int>(type: "integer", nullable: false),
                    is_locked_out = table.Column<bool>(type: "boolean", nullable: false),
                    lockout_expiry_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    password_history = table.Column<string>(type: "text", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_password_credentials", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "user_sessions",
                columns: table => new
                {
                    session_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    branch_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    terminal_ip = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    logged_in_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    logged_out_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_sessions", x => x.session_id);
                });

            migrationBuilder.CreateTable(
                name: "vessel_tracking_records",
                columns: table => new
                {
                    vessel_tracking_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vessel_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    imo_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    flag_country = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    last_reported_port = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    destination_port = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_sanctioned_or_blacklisted = table.Column<bool>(type: "boolean", nullable: false),
                    shipment_reference = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    is_valid_imo_checksum = table.Column<bool>(type: "boolean", nullable: false),
                    has_ais_dark_gap = table.Column<bool>(type: "boolean", nullable: false),
                    ais_gap_hours = table.Column<int>(type: "integer", nullable: false),
                    has_ship_to_ship_transfer = table.Column<bool>(type: "boolean", nullable: false),
                    screening_provider = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    maritime_risk_score = table.Column<int>(type: "integer", nullable: false),
                    screening_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    tracked_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    logged_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vessel_tracking_records", x => x.vessel_tracking_id);
                });

            migrationBuilder.CreateTable(
                name: "bank_guarantee_amendments",
                columns: table => new
                {
                    amendment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_guarantee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amendment_sequence = table.Column<int>(type: "integer", nullable: false),
                    document_mode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    previous_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    new_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    previous_expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    new_expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    additional_commission_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    additional_vat_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    approval_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    discharge_memo_ref = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    amended_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bank_guarantee_amendments", x => x.amendment_id);
                    table.ForeignKey(
                        name: "FK_bank_guarantee_amendments_bank_guarantees_bank_guarantee_id",
                        column: x => x.bank_guarantee_id,
                        principalTable: "bank_guarantees",
                        principalColumn: "bank_guarantee_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bank_guarantee_commission_accruals",
                columns: table => new
                {
                    accrual_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_guarantee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_number = table.Column<int>(type: "integer", nullable: false),
                    accrual_due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    accrual_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_realized = table.Column<bool>(type: "boolean", nullable: false),
                    realized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    realized_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bank_guarantee_commission_accruals", x => x.accrual_item_id);
                    table.ForeignKey(
                        name: "FK_bank_guarantee_commission_accruals_bank_guarantees_bank_gua~",
                        column: x => x.bank_guarantee_id,
                        principalTable: "bank_guarantees",
                        principalColumn: "bank_guarantee_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bank_guarantee_margin_entries",
                columns: table => new
                {
                    margin_entry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_guarantee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    amount_delta_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    resulting_margin_balance_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    voucher_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    officer_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bank_guarantee_margin_entries", x => x.margin_entry_id);
                    table.ForeignKey(
                        name: "FK_bank_guarantee_margin_entries_bank_guarantees_bank_guarante~",
                        column: x => x.bank_guarantee_id,
                        principalTable: "bank_guarantees",
                        principalColumn: "bank_guarantee_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "bulk_corporate_batch_items",
                columns: table => new
                {
                    batch_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    item_index = table.Column<int>(type: "integer", nullable: false),
                    beneficiary_account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    beneficiary_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    reference_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    failure_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    transaction_journal_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bulk_corporate_batch_items", x => new { x.batch_id, x.item_index });
                    table.ForeignKey(
                        name: "FK_bulk_corporate_batch_items_bulk_corporate_batches_batch_id",
                        column: x => x.batch_id,
                        principalTable: "bulk_corporate_batches",
                        principalColumn: "batch_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cfrc_reconciliation_items",
                columns: table => new
                {
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    batch_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reference_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ledger_amount_json = table.Column<string>(type: "text", nullable: false),
                    statement_amount_json = table.Column<string>(type: "text", nullable: false),
                    discrepancy_amount_json = table.Column<string>(type: "text", nullable: false),
                    is_matched = table.Column<bool>(type: "boolean", nullable: false),
                    discrepancy_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cfrc_reconciliation_items", x => x.item_id);
                    table.ForeignKey(
                        name: "FK_cfrc_reconciliation_items_cfrc_reconciliation_batches_batch~",
                        column: x => x.batch_id,
                        principalTable: "cfrc_reconciliation_batches",
                        principalColumn: "batch_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cheque_leaves",
                columns: table => new
                {
                    leaf_id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    book_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    account_number = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    leaf_number = table.Column<long>(type: "bigint", nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    stop_reason = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    stop_notes = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    stopped_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    stopped_by_branch = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    revoked_by_officer_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    revoked_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    paid_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    paid_voucher_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cheque_leaves", x => x.leaf_id);
                    table.ForeignKey(
                        name: "FK_cheque_leaves_cheque_books_book_id",
                        column: x => x.book_id,
                        principalTable: "cheque_books",
                        principalColumn: "book_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "dps_installment_schedules",
                columns: table => new
                {
                    schedule_id = table.Column<string>(type: "character varying(70)", maxLength: 70, nullable: false),
                    dps_account_id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    installment_number = table.Column<int>(type: "integer", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    paid_date = table.Column<DateOnly>(type: "date", nullable: true),
                    due_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    due_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    late_fee_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    late_fee_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    payment_voucher_number = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dps_installment_schedules", x => x.schedule_id);
                    table.ForeignKey(
                        name: "FK_dps_installment_schedules_dps_accounts_dps_account_id",
                        column: x => x.dps_account_id,
                        principalTable: "dps_accounts",
                        principalColumn: "dps_account_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "voucher_entries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    account_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    entry_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    exchange_rate = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    base_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    narration = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    voucher_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_voucher_entries", x => x.id);
                    table.ForeignKey(
                        name: "FK_voucher_entries_financial_vouchers_voucher_id",
                        column: x => x.voucher_id,
                        principalTable: "financial_vouchers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cad_disbursement_checklists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    has_valid_trade_license = table.Column<bool>(type: "boolean", nullable: false),
                    has_audited_balance_sheet = table.Column<bool>(type: "boolean", nullable: false),
                    has_tax_clearance_certificate = table.Column<bool>(type: "boolean", nullable: false),
                    has_legal_vetting_report = table.Column<bool>(type: "boolean", nullable: false),
                    has_statement_of_affairs_cash_flow = table.Column<bool>(type: "boolean", nullable: false),
                    has_cib_clearance = table.Column<bool>(type: "boolean", nullable: false),
                    authenticated_collateral_fsv_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    valuation_surveyor_company = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    valuation_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    cad_officer_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    vetted_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    vetting_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cad_disbursement_checklists", x => x.id);
                    table.ForeignKey(
                        name: "FK_cad_disbursement_checklists_fixed_term_loan_facilities_loan~",
                        column: x => x.loan_account_number,
                        principalTable: "fixed_term_loan_facilities",
                        principalColumn: "account_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "term_loan_part_settlement_records",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    settlement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    prepayment_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    prepayment_fee_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    strategy = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    previous_emi_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    new_emi_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    previous_remaining_tenor = table.Column<int>(type: "integer", nullable: false),
                    new_remaining_tenor = table.Column<int>(type: "integer", nullable: false),
                    previous_maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    new_maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    processed_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_term_loan_part_settlement_records", x => x.id);
                    table.ForeignKey(
                        name: "FK_term_loan_part_settlement_records_fixed_term_loan_facilitie~",
                        column: x => x.loan_account_number,
                        principalTable: "fixed_term_loan_facilities",
                        principalColumn: "account_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "term_loan_repayment_schedules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    installment_number = table.Column<int>(type: "integer", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    opening_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    principal_due_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    interest_due_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_installment_due_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    closing_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    paid_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    paid_interest_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    paid_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_term_loan_repayment_schedules", x => x.id);
                    table.ForeignKey(
                        name: "FK_term_loan_repayment_schedules_fixed_term_loan_facilities_lo~",
                        column: x => x.loan_account_number,
                        principalTable: "fixed_term_loan_facilities",
                        principalColumn: "account_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "term_loan_repricing_records",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    effective_date = table.Column<DateOnly>(type: "date", nullable: false),
                    old_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    new_interest_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    benchmark_spread_reference = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    approved_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_term_loan_repricing_records", x => x.id);
                    table.ForeignKey(
                        name: "FK_term_loan_repricing_records_fixed_term_loan_facilities_loan~",
                        column: x => x.loan_account_number,
                        principalTable: "fixed_term_loan_facilities",
                        principalColumn: "account_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "term_loan_tranches",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    tranche_number = table.Column<int>(type: "integer", nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    disbursed_date = table.Column<DateOnly>(type: "date", nullable: false),
                    disbursed_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    remarks = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_term_loan_tranches", x => x.id);
                    table.ForeignKey(
                        name: "FK_term_loan_tranches_fixed_term_loan_facilities_loan_account_~",
                        column: x => x.loan_account_number,
                        principalTable: "fixed_term_loan_facilities",
                        principalColumn: "account_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "quard_part_settlement_records",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    settlement_amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    settlement_option = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    settlement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    pre_settlement_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    post_settlement_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    pre_settlement_tenor_months = table.Column<int>(type: "integer", nullable: false),
                    post_settlement_tenor_months = table.Column<int>(type: "integer", nullable: false),
                    pre_settlement_installment_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    post_settlement_installment_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    processed_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quard_part_settlement_records", x => x.id);
                    table.ForeignKey(
                        name: "FK_quard_part_settlement_records_quard_loan_facilities_loan_ac~",
                        column: x => x.loan_account_number,
                        principalTable: "quard_loan_facilities",
                        principalColumn: "account_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "quard_repayment_schedule_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    installment_number = table.Column<int>(type: "integer", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    opening_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    principal_due_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    fee_due_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    principal_paid_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    fee_paid_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    closing_principal_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    paid_date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quard_repayment_schedule_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_quard_repayment_schedule_items_quard_loan_facilities_loan_a~",
                        column: x => x.loan_account_number,
                        principalTable: "quard_loan_facilities",
                        principalColumn: "account_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "quard_tranches",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    loan_account_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    tranche_number = table.Column<int>(type: "integer", nullable: false),
                    amount_bdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    disbursed_date = table.Column<DateOnly>(type: "date", nullable: false),
                    disbursed_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    disbursed_to_account = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    remarks = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quard_tranches", x => x.id);
                    table.ForeignKey(
                        name: "FK_quard_tranches_quard_loan_facilities_loan_account_number",
                        column: x => x.loan_account_number,
                        principalTable: "quard_loan_facilities",
                        principalColumn: "account_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trade_b2b_document_receipts",
                columns: table => new
                {
                    receipt_id = table.Column<Guid>(type: "uuid", nullable: false),
                    b2b_lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    document_ref_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    document_received_date = table.Column<DateOnly>(type: "date", nullable: false),
                    acceptance_date = table.Column<DateOnly>(type: "date", nullable: true),
                    maturity_date = table.Column<DateOnly>(type: "date", nullable: false),
                    bill_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    discrepancy_details = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    recorded_by_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_b2b_document_receipts", x => x.receipt_id);
                    table.ForeignKey(
                        name: "FK_trade_b2b_document_receipts_trade_b2b_lcs_b2b_lc_number",
                        column: x => x.b2b_lc_number,
                        principalTable: "trade_b2b_lcs",
                        principalColumn: "b2b_lc_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trade_b2b_history_entries",
                columns: table => new
                {
                    history_id = table.Column<Guid>(type: "uuid", nullable: false),
                    b2b_lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    event_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    remarks = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    special_instruction = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    linked_sg_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    actor_user_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    created_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_b2b_history_entries", x => x.history_id);
                    table.ForeignKey(
                        name: "FK_trade_b2b_history_entries_trade_b2b_lcs_b2b_lc_number",
                        column: x => x.b2b_lc_number,
                        principalTable: "trade_b2b_lcs",
                        principalColumn: "b2b_lc_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "trade_lc_amendments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    lc_number = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    amendment_number = table.Column<int>(type: "integer", nullable: false),
                    amendment_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    amount_delta_json = table.Column<string>(type: "text", nullable: false),
                    new_expiry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    new_shipment_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    narrative = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    maker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    checker_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    authorized_at_utc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    mt707_message_json = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trade_lc_amendments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_trade_lc_amendments_trade_documentary_credits_lc_number",
                        column: x => x.lc_number,
                        principalTable: "trade_documentary_credits",
                        principalColumn: "lc_number",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_account_ledger_entries_account_number_value_date",
                table: "account_ledger_entries",
                columns: new[] { "account_number", "value_date" });

            migrationBuilder.CreateIndex(
                name: "IX_account_ledger_entries_booking_time_utc",
                table: "account_ledger_entries",
                column: "booking_time_utc");

            migrationBuilder.CreateIndex(
                name: "ix_account_restraints_account",
                table: "account_restraints",
                column: "account_number");

            migrationBuilder.CreateIndex(
                name: "ix_account_restraints_status",
                table: "account_restraints",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_account_restraints_type",
                table: "account_restraints",
                column: "restraint_type");

            migrationBuilder.CreateIndex(
                name: "IX_account_signatory_mandates_account_number",
                table: "account_signatory_mandates",
                column: "account_number");

            migrationBuilder.CreateIndex(
                name: "IX_adc_transactions_stan_rrn",
                table: "adc_transactions",
                columns: new[] { "stan", "rrn" });

            migrationBuilder.CreateIndex(
                name: "IX_admin_change_requests_created_at_utc",
                table: "admin_change_requests",
                column: "created_at_utc");

            migrationBuilder.CreateIndex(
                name: "IX_admin_change_requests_maker_user_id",
                table: "admin_change_requests",
                column: "maker_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_admin_change_requests_status",
                table: "admin_change_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_ai_advisory_queries_created_at_utc",
                table: "ai_advisory_queries",
                column: "created_at_utc");

            migrationBuilder.CreateIndex(
                name: "IX_ai_advisory_queries_officer_user_id",
                table: "ai_advisory_queries",
                column: "officer_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_al_wadiah_cif",
                table: "al_wadiah_accounts",
                column: "cif");

            migrationBuilder.CreateIndex(
                name: "ux_al_wadiah_account_number",
                table: "al_wadiah_accounts",
                column: "account_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_audit_journal_entries_current_entry_hash",
                table: "audit_journal_entries",
                column: "current_entry_hash");

            migrationBuilder.CreateIndex(
                name: "IX_audit_journal_entries_timestamp_utc",
                table: "audit_journal_entries",
                column: "timestamp_utc");

            migrationBuilder.CreateIndex(
                name: "IX_back_value_audit_journal_entries_booking_date",
                table: "back_value_audit_journal_entries",
                column: "booking_date");

            migrationBuilder.CreateIndex(
                name: "IX_back_value_audit_journal_entries_branch_code",
                table: "back_value_audit_journal_entries",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_back_value_audit_journal_entries_value_date",
                table: "back_value_audit_journal_entries",
                column: "value_date");

            migrationBuilder.CreateIndex(
                name: "IX_back_value_transaction_requests_booking_date",
                table: "back_value_transaction_requests",
                column: "booking_date");

            migrationBuilder.CreateIndex(
                name: "IX_back_value_transaction_requests_maker_user_id",
                table: "back_value_transaction_requests",
                column: "maker_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_back_value_transaction_requests_status",
                table: "back_value_transaction_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_back_value_transaction_requests_value_date",
                table: "back_value_transaction_requests",
                column: "value_date");

            migrationBuilder.CreateIndex(
                name: "IX_bank_guarantee_amendments_bank_guarantee_id",
                table: "bank_guarantee_amendments",
                column: "bank_guarantee_id");

            migrationBuilder.CreateIndex(
                name: "IX_bank_guarantee_commission_accruals_accrual_due_date",
                table: "bank_guarantee_commission_accruals",
                column: "accrual_due_date");

            migrationBuilder.CreateIndex(
                name: "IX_bank_guarantee_commission_accruals_bank_guarantee_id",
                table: "bank_guarantee_commission_accruals",
                column: "bank_guarantee_id");

            migrationBuilder.CreateIndex(
                name: "IX_bank_guarantee_margin_entries_bank_guarantee_id",
                table: "bank_guarantee_margin_entries",
                column: "bank_guarantee_id");

            migrationBuilder.CreateIndex(
                name: "IX_bank_guarantees_bg_number",
                table: "bank_guarantees",
                column: "bg_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_bank_guarantees_issuing_branch_code",
                table: "bank_guarantees",
                column: "issuing_branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_bank_guarantees_status",
                table: "bank_guarantees",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_bills_for_collection_BillNumber",
                table: "bills_for_collection",
                column: "BillNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_bills_for_collection_CustomerAccountNumber",
                table: "bills_for_collection",
                column: "CustomerAccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_bills_for_collection_CustomerCif",
                table: "bills_for_collection",
                column: "CustomerCif");

            migrationBuilder.CreateIndex(
                name: "ix_branch_vaults_branch_code",
                table: "branch_vaults",
                column: "branch_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_bulk_batch_items_beneficiary",
                table: "bulk_corporate_batch_items",
                column: "beneficiary_account_number");

            migrationBuilder.CreateIndex(
                name: "ix_bulk_batches_corp_account",
                table: "bulk_corporate_batches",
                column: "corporate_debit_account");

            migrationBuilder.CreateIndex(
                name: "ix_bulk_batches_status",
                table: "bulk_corporate_batches",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_cad_disbursement_checklists_loan_account_number",
                table: "cad_disbursement_checklists",
                column: "loan_account_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cad_disbursement_checklists_status",
                table: "cad_disbursement_checklists",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_cfrc_reconciliation_batches_batch_date_nostro_account_code",
                table: "cfrc_reconciliation_batches",
                columns: new[] { "batch_date", "nostro_account_code" });

            migrationBuilder.CreateIndex(
                name: "IX_cfrc_reconciliation_items_batch_id",
                table: "cfrc_reconciliation_items",
                column: "batch_id");

            migrationBuilder.CreateIndex(
                name: "IX_cfrc_reconciliation_items_reference_number",
                table: "cfrc_reconciliation_items",
                column: "reference_number");

            migrationBuilder.CreateIndex(
                name: "IX_cfrc_remittance_transactions_channel",
                table: "cfrc_remittance_transactions",
                column: "channel");

            migrationBuilder.CreateIndex(
                name: "IX_cfrc_remittance_transactions_direction",
                table: "cfrc_remittance_transactions",
                column: "direction");

            migrationBuilder.CreateIndex(
                name: "IX_cfrc_remittance_transactions_nostro_account_code",
                table: "cfrc_remittance_transactions",
                column: "nostro_account_code");

            migrationBuilder.CreateIndex(
                name: "IX_cfrc_remittance_transactions_status",
                table: "cfrc_remittance_transactions",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_chart_of_accounts_category",
                table: "chart_of_accounts",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "ix_chart_of_accounts_parent_code",
                table: "chart_of_accounts",
                column: "parent_code");

            migrationBuilder.CreateIndex(
                name: "IX_cheque_books_account_number",
                table: "cheque_books",
                column: "account_number");

            migrationBuilder.CreateIndex(
                name: "IX_cheque_books_status",
                table: "cheque_books",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_cheque_dishonour_records_ChequeNumber",
                table: "cheque_dishonour_records",
                column: "ChequeNumber");

            migrationBuilder.CreateIndex(
                name: "IX_cheque_dishonour_records_DrawerAccountNumber",
                table: "cheque_dishonour_records",
                column: "DrawerAccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_cheque_dishonour_records_DrawerCif",
                table: "cheque_dishonour_records",
                column: "DrawerCif");

            migrationBuilder.CreateIndex(
                name: "IX_cheque_dishonour_records_MemoReferenceNumber",
                table: "cheque_dishonour_records",
                column: "MemoReferenceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cheque_leaves_account_number_leaf_number",
                table: "cheque_leaves",
                columns: new[] { "account_number", "leaf_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cheque_leaves_book_id",
                table: "cheque_leaves",
                column: "book_id");

            migrationBuilder.CreateIndex(
                name: "IX_cheque_leaves_status",
                table: "cheque_leaves",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_facilities_branch_code",
                table: "continuous_loan_facilities",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_facilities_cif_number",
                table: "continuous_loan_facilities",
                column: "cif_number");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_facilities_classification",
                table: "continuous_loan_facilities",
                column: "classification");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_facilities_expiry_date",
                table: "continuous_loan_facilities",
                column: "expiry_date");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_facilities_renewal_status",
                table: "continuous_loan_facilities",
                column: "renewal_status");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_godown_inspections_inspection_date",
                table: "continuous_loan_godown_inspections",
                column: "inspection_date");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_godown_inspections_loan_account_number",
                table: "continuous_loan_godown_inspections",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_renewal_records_loan_account_number",
                table: "continuous_loan_renewal_records",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_renewal_records_renewal_date",
                table: "continuous_loan_renewal_records",
                column: "renewal_date");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_stock_statements_as_of_period_date",
                table: "continuous_loan_stock_statements",
                column: "as_of_period_date");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_stock_statements_loan_account_number",
                table: "continuous_loan_stock_statements",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_tod_records_loan_account_number",
                table: "continuous_loan_tod_records",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_continuous_loan_tod_records_status",
                table: "continuous_loan_tod_records",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_corporate_customer_entities_registration_number",
                table: "corporate_customer_entities",
                column: "registration_number");

            migrationBuilder.CreateIndex(
                name: "IX_crm_borrower_icrr_assessments_cif_number",
                table: "crm_borrower_icrr_assessments",
                column: "cif_number");

            migrationBuilder.CreateIndex(
                name: "IX_crm_customer_risk_assessments_cif_number",
                table: "crm_customer_risk_assessments",
                column: "cif_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_crm_fatca_compliance_profiles_cif_number",
                table: "crm_fatca_compliance_profiles",
                column: "cif_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_crm_sanction_screening_records_cif_number",
                table: "crm_sanction_screening_records",
                column: "cif_number");

            migrationBuilder.CreateIndex(
                name: "IX_crm_sanction_screening_records_screened_full_name",
                table: "crm_sanction_screening_records",
                column: "screened_full_name");

            migrationBuilder.CreateIndex(
                name: "IX_customer_document_records_customer_cif",
                table: "customer_document_records",
                column: "customer_cif");

            migrationBuilder.CreateIndex(
                name: "ix_customer_broadcasts_active_channel",
                table: "customer_security_broadcasts",
                columns: new[] { "is_active", "channel" });

            migrationBuilder.CreateIndex(
                name: "ix_customers_mobile",
                table: "customers",
                column: "mobile_number");

            migrationBuilder.CreateIndex(
                name: "ix_customers_national_id",
                table: "customers",
                column: "national_id");

            migrationBuilder.CreateIndex(
                name: "ix_customers_tax_id",
                table: "customers",
                column: "tax_id");

            migrationBuilder.CreateIndex(
                name: "IX_demand_loan_facilities_branch_code",
                table: "demand_loan_facilities",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_demand_loan_facilities_loan_reference_number",
                table: "demand_loan_facilities",
                column: "loan_reference_number");

            migrationBuilder.CreateIndex(
                name: "IX_demand_loan_facilities_status",
                table: "demand_loan_facilities",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_deposit_accounts_branch",
                table: "deposit_accounts",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "ix_deposit_accounts_cif",
                table: "deposit_accounts",
                column: "cif_number");

            migrationBuilder.CreateIndex(
                name: "ix_deposit_accounts_status",
                table: "deposit_accounts",
                column: "operating_status");

            migrationBuilder.CreateIndex(
                name: "IX_deposit_lien_facilities_deposit_account_id",
                table: "deposit_lien_facilities",
                column: "deposit_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_deposit_lien_facilities_loan_account_id",
                table: "deposit_lien_facilities",
                column: "loan_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_deposit_lien_facilities_status",
                table: "deposit_lien_facilities",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_dps_accounts_dps_account_number",
                table: "dps_accounts",
                column: "dps_account_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dps_accounts_linked_casa_account_number",
                table: "dps_accounts",
                column: "linked_casa_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_dps_accounts_status",
                table: "dps_accounts",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_dps_installment_schedules_dps_account_id_installment_number",
                table: "dps_installment_schedules",
                columns: new[] { "dps_account_id", "installment_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dps_installment_schedules_due_date",
                table: "dps_installment_schedules",
                column: "due_date");

            migrationBuilder.CreateIndex(
                name: "ix_employee_certifications_employee",
                table: "employee_training_certifications",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employee_certifications_expiry",
                table: "employee_training_certifications",
                column: "expires_at_utc");

            migrationBuilder.CreateIndex(
                name: "ix_financial_vouchers_branch",
                table: "financial_vouchers",
                column: "branch_sol");

            migrationBuilder.CreateIndex(
                name: "ix_financial_vouchers_date",
                table: "financial_vouchers",
                column: "value_date");

            migrationBuilder.CreateIndex(
                name: "ix_financial_vouchers_status",
                table: "financial_vouchers",
                column: "voucher_status");

            migrationBuilder.CreateIndex(
                name: "ux_financial_vouchers_number",
                table: "financial_vouchers",
                column: "voucher_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_fixed_term_loan_facilities_branch_code",
                table: "fixed_term_loan_facilities",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_fixed_term_loan_facilities_cif_number",
                table: "fixed_term_loan_facilities",
                column: "cif_number");

            migrationBuilder.CreateIndex(
                name: "IX_fixed_term_loan_facilities_classification",
                table: "fixed_term_loan_facilities",
                column: "classification");

            migrationBuilder.CreateIndex(
                name: "IX_fixed_term_loan_facilities_maturity_date",
                table: "fixed_term_loan_facilities",
                column: "maturity_date");

            migrationBuilder.CreateIndex(
                name: "IX_fixed_term_loan_facilities_status",
                table: "fixed_term_loan_facilities",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_foreign_remittance_transactions_transaction_reference",
                table: "foreign_remittance_transactions",
                column: "transaction_reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_government_incentive_claim_batches_batch_number",
                table: "government_incentive_claim_batches",
                column: "batch_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inland_bills_purchased_CustomerAccountNumber",
                table: "inland_bills_purchased",
                column: "CustomerAccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_inland_bills_purchased_CustomerCif",
                table: "inland_bills_purchased",
                column: "CustomerCif");

            migrationBuilder.CreateIndex(
                name: "IX_inland_bills_purchased_IbpReferenceNumber",
                table: "inland_bills_purchased",
                column: "IbpReferenceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_linked_transaction_reversal_records_original_voucher_id",
                table: "linked_transaction_reversal_records",
                column: "original_voucher_id");

            migrationBuilder.CreateIndex(
                name: "IX_linked_transaction_reversal_records_original_voucher_number",
                table: "linked_transaction_reversal_records",
                column: "original_voucher_number");

            migrationBuilder.CreateIndex(
                name: "IX_linked_transaction_reversal_records_reversed_at_utc",
                table: "linked_transaction_reversal_records",
                column: "reversed_at_utc");

            migrationBuilder.CreateIndex(
                name: "ix_loan_accounts_branch",
                table: "loan_accounts",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "ix_loan_accounts_cif",
                table: "loan_accounts",
                column: "cif_number");

            migrationBuilder.CreateIndex(
                name: "ix_loan_accounts_classification",
                table: "loan_accounts",
                column: "classification_grade");

            migrationBuilder.CreateIndex(
                name: "ix_loan_reschedules_account",
                table: "loan_reschedule_records",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "ix_loan_write_offs_account",
                table: "loan_write_off_records",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "ix_loan_write_offs_cif",
                table: "loan_write_off_records",
                column: "customer_cif");

            migrationBuilder.CreateIndex(
                name: "ix_master_export_lc_job",
                table: "master_export_lcs",
                column: "job_number");

            migrationBuilder.CreateIndex(
                name: "ix_mtm_batches_reference",
                table: "mtm_revaluation_batches",
                column: "batch_reference");

            migrationBuilder.CreateIndex(
                name: "ix_multi_account_sweep_rules_master",
                table: "multi_account_sweep_rules",
                column: "master_account_number");

            migrationBuilder.CreateIndex(
                name: "ix_murabaha_cif",
                table: "murabaha_financing_facilities",
                column: "cif");

            migrationBuilder.CreateIndex(
                name: "ux_murabaha_facility_number",
                table: "murabaha_financing_facilities",
                column: "facility_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_nostro_account_status",
                table: "nostro_mirror_reconciliation_items",
                columns: new[] { "nostro_account_code", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_nostro_local_ref",
                table: "nostro_mirror_reconciliation_items",
                column: "local_book_reference");

            migrationBuilder.CreateIndex(
                name: "IX_payment_instrument_stock_books_branch_code",
                table: "payment_instrument_stock_books",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_payment_instrument_stock_books_branch_code_instrument_type",
                table: "payment_instrument_stock_books",
                columns: new[] { "branch_code", "instrument_type" });

            migrationBuilder.CreateIndex(
                name: "IX_payment_instrument_stock_books_instrument_type",
                table: "payment_instrument_stock_books",
                column: "instrument_type");

            migrationBuilder.CreateIndex(
                name: "IX_payment_instruments_drawee_branch_code",
                table: "payment_instruments",
                column: "drawee_branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_payment_instruments_instrument_number",
                table: "payment_instruments",
                column: "instrument_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_payment_instruments_instrument_type",
                table: "payment_instruments",
                column: "instrument_type");

            migrationBuilder.CreateIndex(
                name: "IX_payment_instruments_issue_date",
                table: "payment_instruments",
                column: "issue_date");

            migrationBuilder.CreateIndex(
                name: "IX_payment_instruments_issuing_branch_code",
                table: "payment_instruments",
                column: "issuing_branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_payment_instruments_status",
                table: "payment_instruments",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_qualitative_judgments_account",
                table: "qualitative_judgment_records",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "ix_qualitative_judgments_account_active",
                table: "qualitative_judgment_records",
                columns: new[] { "loan_account_number", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ix_quard_cif",
                table: "quard_financing_facilities",
                column: "cif");

            migrationBuilder.CreateIndex(
                name: "ux_quard_facility_number",
                table: "quard_financing_facilities",
                column: "facility_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_quard_loan_facilities_branch_code",
                table: "quard_loan_facilities",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_quard_loan_facilities_cif_number",
                table: "quard_loan_facilities",
                column: "cif_number");

            migrationBuilder.CreateIndex(
                name: "IX_quard_loan_facilities_classification_status",
                table: "quard_loan_facilities",
                column: "classification_status");

            migrationBuilder.CreateIndex(
                name: "IX_quard_loan_facilities_maturity_date",
                table: "quard_loan_facilities",
                column: "maturity_date");

            migrationBuilder.CreateIndex(
                name: "IX_quard_loan_facilities_quard_type",
                table: "quard_loan_facilities",
                column: "quard_type");

            migrationBuilder.CreateIndex(
                name: "IX_quard_loan_facilities_status",
                table: "quard_loan_facilities",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_quard_part_settlement_records_loan_account_number",
                table: "quard_part_settlement_records",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_quard_part_settlement_records_settlement_date",
                table: "quard_part_settlement_records",
                column: "settlement_date");

            migrationBuilder.CreateIndex(
                name: "IX_quard_repayment_schedule_items_due_date",
                table: "quard_repayment_schedule_items",
                column: "due_date");

            migrationBuilder.CreateIndex(
                name: "IX_quard_repayment_schedule_items_loan_account_number_installm~",
                table: "quard_repayment_schedule_items",
                columns: new[] { "loan_account_number", "installment_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_quard_repayment_schedule_items_status",
                table: "quard_repayment_schedule_items",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_quard_tranches_disbursed_date",
                table: "quard_tranches",
                column: "disbursed_date");

            migrationBuilder.CreateIndex(
                name: "IX_quard_tranches_loan_account_number_tranche_number",
                table: "quard_tranches",
                columns: new[] { "loan_account_number", "tranche_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_reconciliation_aging_items_aging_bucket",
                table: "reconciliation_aging_items",
                column: "aging_bucket");

            migrationBuilder.CreateIndex(
                name: "IX_reconciliation_aging_items_channel_type",
                table: "reconciliation_aging_items",
                column: "channel_type");

            migrationBuilder.CreateIndex(
                name: "IX_reconciliation_aging_items_is_resolved",
                table: "reconciliation_aging_items",
                column: "is_resolved");

            migrationBuilder.CreateIndex(
                name: "IX_reconciliation_aging_items_trace_reference_number",
                table: "reconciliation_aging_items",
                column: "trace_reference_number");

            migrationBuilder.CreateIndex(
                name: "IX_regulatory_knowledge_documents_module_reference",
                table: "regulatory_knowledge_documents",
                column: "module_reference");

            migrationBuilder.CreateIndex(
                name: "IX_remittance_stop_payment_journals_action_date_utc",
                table: "remittance_stop_payment_journals",
                column: "action_date_utc");

            migrationBuilder.CreateIndex(
                name: "IX_remittance_stop_payment_journals_branch_code",
                table: "remittance_stop_payment_journals",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_remittance_stop_payment_journals_instrument_number",
                table: "remittance_stop_payment_journals",
                column: "instrument_number");

            migrationBuilder.CreateIndex(
                name: "IX_security_deposit_receipts_branch_code",
                table: "security_deposit_receipts",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_security_deposit_receipts_sdr_number",
                table: "security_deposit_receipts",
                column: "sdr_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_security_deposit_receipts_status",
                table: "security_deposit_receipts",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_security_deposit_receipts_tender_rfp_number",
                table: "security_deposit_receipts",
                column: "tender_rfp_number");

            migrationBuilder.CreateIndex(
                name: "ix_tawidh_facility_reference",
                table: "shariah_tawidh_charity_funds",
                column: "facility_reference");

            migrationBuilder.CreateIndex(
                name: "ix_tawidh_status",
                table: "shariah_tawidh_charity_funds",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_specimen_signatures_customer_cif",
                table: "specimen_signatures",
                column: "customer_cif");

            migrationBuilder.CreateIndex(
                name: "IX_standing_instructions_next_execution_date",
                table: "standing_instructions",
                column: "next_execution_date");

            migrationBuilder.CreateIndex(
                name: "IX_standing_instructions_source_account_number",
                table: "standing_instructions",
                column: "source_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_statutory_certificate_issuances_account_number",
                table: "statutory_certificate_issuances",
                column: "account_number");

            migrationBuilder.CreateIndex(
                name: "IX_statutory_certificate_issuances_certificate_number",
                table: "statutory_certificate_issuances",
                column: "certificate_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_statutory_reports_hash",
                table: "statutory_report_archives",
                column: "content_hash");

            migrationBuilder.CreateIndex(
                name: "ix_statutory_reports_type_date",
                table: "statutory_report_archives",
                columns: new[] { "report_type", "reporting_cutoff_date" });

            migrationBuilder.CreateIndex(
                name: "ix_statutory_reserves_date",
                table: "statutory_reserve_assessments",
                column: "assessment_date");

            migrationBuilder.CreateIndex(
                name: "IX_sweep_account_rules_primary_account_number",
                table: "sweep_account_rules",
                column: "primary_account_number");

            migrationBuilder.CreateIndex(
                name: "ix_user_manuals_module",
                table: "system_user_manual_topics",
                column: "module_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbml_semantic_assessments_evaluated_at_utc",
                table: "tbml_semantic_assessments",
                column: "evaluated_at_utc");

            migrationBuilder.CreateIndex(
                name: "IX_tbml_semantic_assessments_lc_reference",
                table: "tbml_semantic_assessments",
                column: "lc_reference");

            migrationBuilder.CreateIndex(
                name: "IX_telegraphic_transfers_drawee_branch_code",
                table: "telegraphic_transfers",
                column: "drawee_branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_telegraphic_transfers_issue_date",
                table: "telegraphic_transfers",
                column: "issue_date");

            migrationBuilder.CreateIndex(
                name: "IX_telegraphic_transfers_issuing_branch_code",
                table: "telegraphic_transfers",
                column: "issuing_branch_code");

            migrationBuilder.CreateIndex(
                name: "IX_telegraphic_transfers_status",
                table: "telegraphic_transfers",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_telegraphic_transfers_tt_number",
                table: "telegraphic_transfers",
                column: "tt_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_teller_drawers_branch",
                table: "teller_drawers",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "ix_teller_drawers_cashier_date",
                table: "teller_drawers",
                columns: new[] { "cashier_user_id", "operating_date" });

            migrationBuilder.CreateIndex(
                name: "IX_term_deposit_contracts_fdr_account_number",
                table: "term_deposit_contracts",
                column: "fdr_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_term_deposit_contracts_maturity_date",
                table: "term_deposit_contracts",
                column: "maturity_date");

            migrationBuilder.CreateIndex(
                name: "IX_term_deposit_contracts_operative_account_number",
                table: "term_deposit_contracts",
                column: "operative_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_term_deposit_contracts_status",
                table: "term_deposit_contracts",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_part_settlement_records_loan_account_number",
                table: "term_loan_part_settlement_records",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_part_settlement_records_settlement_date",
                table: "term_loan_part_settlement_records",
                column: "settlement_date");

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_repayment_schedules_due_date",
                table: "term_loan_repayment_schedules",
                column: "due_date");

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_repayment_schedules_loan_account_number_installme~",
                table: "term_loan_repayment_schedules",
                columns: new[] { "loan_account_number", "installment_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_repayment_schedules_status",
                table: "term_loan_repayment_schedules",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_repricing_records_effective_date",
                table: "term_loan_repricing_records",
                column: "effective_date");

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_repricing_records_loan_account_number",
                table: "term_loan_repricing_records",
                column: "loan_account_number");

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_tranches_disbursed_date",
                table: "term_loan_tranches",
                column: "disbursed_date");

            migrationBuilder.CreateIndex(
                name: "IX_term_loan_tranches_loan_account_number_tranche_number",
                table: "term_loan_tranches",
                columns: new[] { "loan_account_number", "tranche_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_trade_adv_applicant",
                table: "trade_advance_import_payments",
                column: "applicant_id");

            migrationBuilder.CreateIndex(
                name: "ix_trade_adv_status",
                table: "trade_advance_import_payments",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_trade_b2b_document_receipts_b2b_lc_number",
                table: "trade_b2b_document_receipts",
                column: "b2b_lc_number");

            migrationBuilder.CreateIndex(
                name: "IX_trade_b2b_history_entries_b2b_lc_number",
                table: "trade_b2b_history_entries",
                column: "b2b_lc_number");

            migrationBuilder.CreateIndex(
                name: "IX_trade_b2b_lcs_master_lc_number",
                table: "trade_b2b_lcs",
                column: "master_lc_number");

            migrationBuilder.CreateIndex(
                name: "IX_trade_b2b_lcs_status",
                table: "trade_b2b_lcs",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_trade_common_clauses_clause_code",
                table: "trade_common_clauses",
                column: "clause_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_trade_boe_bill",
                table: "trade_customs_bills_of_entry",
                column: "bill_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_boe_lc",
                table: "trade_customs_bills_of_entry",
                column: "lc_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_lc_applicant",
                table: "trade_documentary_credits",
                column: "applicant_id");

            migrationBuilder.CreateIndex(
                name: "ix_trade_lc_branch",
                table: "trade_documentary_credits",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "ix_trade_lc_status",
                table: "trade_documentary_credits",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_trade_exp_branch",
                table: "trade_exp_regulatory_trackings",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "ix_trade_exp_deadline",
                table: "trade_exp_regulatory_trackings",
                column: "realization_deadline_date");

            migrationBuilder.CreateIndex(
                name: "ix_trade_exp_status",
                table: "trade_exp_regulatory_trackings",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_trade_exp_bill_exp",
                table: "trade_export_bills",
                column: "exp_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_exp_bill_job",
                table: "trade_export_bills",
                column: "job_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_exp_bill_master_lc",
                table: "trade_export_bills",
                column: "master_lc_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_exp_bill_status",
                table: "trade_export_bills",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_trade_dist_bill",
                table: "trade_export_proceeds_distributions",
                column: "bill_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_dist_prc",
                table: "trade_export_proceeds_distributions",
                column: "prc_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_dist_ref",
                table: "trade_export_proceeds_distributions",
                column: "realization_reference");

            migrationBuilder.CreateIndex(
                name: "ix_trade_bill_lc",
                table: "trade_import_bills",
                column: "lc_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_bill_status",
                table: "trade_import_bills",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_trade_inward_col_drawee",
                table: "trade_inward_collections",
                column: "drawee_cif");

            migrationBuilder.CreateIndex(
                name: "ix_trade_inward_col_status",
                table: "trade_inward_collections",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_trade_lc_amendment_num",
                table: "trade_lc_amendments",
                columns: new[] { "lc_number", "amendment_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_trade_pc_job",
                table: "trade_packing_credit_facilities",
                column: "job_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_pc_master_lc",
                table: "trade_packing_credit_facilities",
                column: "master_lc_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_pc_status",
                table: "trade_packing_credit_facilities",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_trade_post_loan_bill",
                table: "trade_post_import_loans",
                column: "bill_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_post_loan_cif",
                table: "trade_post_import_loans",
                column: "customer_cif");

            migrationBuilder.CreateIndex(
                name: "ix_trade_post_loan_lc",
                table: "trade_post_import_loans",
                column: "lc_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_prc_bill",
                table: "trade_proceeds_realization_certificates",
                column: "bill_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_prc_exp",
                table: "trade_proceeds_realization_certificates",
                column: "exp_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_prc_master_lc",
                table: "trade_proceeds_realization_certificates",
                column: "master_lc_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_sg_branch",
                table: "trade_shipping_guarantees",
                column: "branch_code");

            migrationBuilder.CreateIndex(
                name: "ix_trade_sg_lc",
                table: "trade_shipping_guarantees",
                column: "lc_number");

            migrationBuilder.CreateIndex(
                name: "ix_trade_sg_status",
                table: "trade_shipping_guarantees",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_training_simulations_trainee",
                table: "training_simulation_sessions",
                column: "trainee_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_treasury_limits_type_id",
                table: "treasury_limit_profiles",
                columns: new[] { "limit_type", "identifier" });

            migrationBuilder.CreateIndex(
                name: "ix_unclaimed_deposits_account",
                table: "unclaimed_deposit_items",
                column: "account_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_unclaimed_deposits_status",
                table: "unclaimed_deposit_items",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_user_active_sessions_is_active",
                table: "user_active_sessions",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "IX_user_active_sessions_login_time_utc",
                table: "user_active_sessions",
                column: "login_time_utc");

            migrationBuilder.CreateIndex(
                name: "IX_user_active_sessions_user_id",
                table: "user_active_sessions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ux_active_user_session",
                table: "user_sessions",
                column: "user_id",
                unique: true,
                filter: "is_active = true");

            migrationBuilder.CreateIndex(
                name: "ix_voucher_entries_account_code",
                table: "voucher_entries",
                column: "account_code");

            migrationBuilder.CreateIndex(
                name: "ix_voucher_entries_voucher_id",
                table: "voucher_entries",
                column: "voucher_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "account_ledger_entries");

            migrationBuilder.DropTable(
                name: "account_restraints");

            migrationBuilder.DropTable(
                name: "account_signatory_mandates");

            migrationBuilder.DropTable(
                name: "adc_reconciliation_batches");

            migrationBuilder.DropTable(
                name: "adc_transactions");

            migrationBuilder.DropTable(
                name: "admin_action_proposals");

            migrationBuilder.DropTable(
                name: "admin_audit_journals");

            migrationBuilder.DropTable(
                name: "admin_change_requests");

            migrationBuilder.DropTable(
                name: "agricultural_loan_facilities");

            migrationBuilder.DropTable(
                name: "ai_advisory_queries");

            migrationBuilder.DropTable(
                name: "al_wadiah_accounts");

            migrationBuilder.DropTable(
                name: "atm_terminals");

            migrationBuilder.DropTable(
                name: "audit_journal_entries");

            migrationBuilder.DropTable(
                name: "back_value_audit_journal_entries");

            migrationBuilder.DropTable(
                name: "back_value_transaction_requests");

            migrationBuilder.DropTable(
                name: "bank_global_parameters");

            migrationBuilder.DropTable(
                name: "bank_guarantee_amendments");

            migrationBuilder.DropTable(
                name: "bank_guarantee_commission_accruals");

            migrationBuilder.DropTable(
                name: "bank_guarantee_margin_entries");

            migrationBuilder.DropTable(
                name: "beftn_batch_items");

            migrationBuilder.DropTable(
                name: "bfiu_regulatory_reports");

            migrationBuilder.DropTable(
                name: "bill_discounting_facilities");

            migrationBuilder.DropTable(
                name: "bills_for_collection");

            migrationBuilder.DropTable(
                name: "branch_operating_days");

            migrationBuilder.DropTable(
                name: "branch_vaults");

            migrationBuilder.DropTable(
                name: "break_glass_emergency_sessions");

            migrationBuilder.DropTable(
                name: "bulk_corporate_batch_items");

            migrationBuilder.DropTable(
                name: "cad_disbursement_checklists");

            migrationBuilder.DropTable(
                name: "cfrc_reconciliation_items");

            migrationBuilder.DropTable(
                name: "cfrc_remittance_transactions");

            migrationBuilder.DropTable(
                name: "chart_of_accounts");

            migrationBuilder.DropTable(
                name: "cheque_clearing_items");

            migrationBuilder.DropTable(
                name: "cheque_dishonour_records");

            migrationBuilder.DropTable(
                name: "cheque_leaves");

            migrationBuilder.DropTable(
                name: "continuous_loan_facilities");

            migrationBuilder.DropTable(
                name: "continuous_loan_godown_inspections");

            migrationBuilder.DropTable(
                name: "continuous_loan_renewal_records");

            migrationBuilder.DropTable(
                name: "continuous_loan_stock_statements");

            migrationBuilder.DropTable(
                name: "continuous_loan_tod_records");

            migrationBuilder.DropTable(
                name: "corporate_customer_entities");

            migrationBuilder.DropTable(
                name: "corporate_groups");

            migrationBuilder.DropTable(
                name: "crm_borrower_icrr_assessments");

            migrationBuilder.DropTable(
                name: "crm_customer_risk_assessments");

            migrationBuilder.DropTable(
                name: "crm_fatca_compliance_profiles");

            migrationBuilder.DropTable(
                name: "crm_sanction_screening_records");

            migrationBuilder.DropTable(
                name: "customer_document_records");

            migrationBuilder.DropTable(
                name: "customer_security_broadcasts");

            migrationBuilder.DropTable(
                name: "customer_transaction_profiles");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "daily_clean_cash_sheets");

            migrationBuilder.DropTable(
                name: "daily_eod_balancing_sheets");

            migrationBuilder.DropTable(
                name: "demand_loan_facilities");

            migrationBuilder.DropTable(
                name: "deposit_accounts");

            migrationBuilder.DropTable(
                name: "deposit_lien_facilities");

            migrationBuilder.DropTable(
                name: "deposit_multiplication_accounts");

            migrationBuilder.DropTable(
                name: "dispute_claims");

            migrationBuilder.DropTable(
                name: "dps_installment_schedules");

            migrationBuilder.DropTable(
                name: "employee_training_certifications");

            migrationBuilder.DropTable(
                name: "foreign_remittance_transactions");

            migrationBuilder.DropTable(
                name: "government_incentive_claim_batches");

            migrationBuilder.DropTable(
                name: "inland_bills_purchased");

            migrationBuilder.DropTable(
                name: "inter_branch_payment_instruments");

            migrationBuilder.DropTable(
                name: "linked_transaction_reversal_records");

            migrationBuilder.DropTable(
                name: "loan_accounts");

            migrationBuilder.DropTable(
                name: "loan_reschedule_records");

            migrationBuilder.DropTable(
                name: "loan_write_off_records");

            migrationBuilder.DropTable(
                name: "master_export_lcs");

            migrationBuilder.DropTable(
                name: "mtm_revaluation_batches");

            migrationBuilder.DropTable(
                name: "mudaraba_investment_pools");

            migrationBuilder.DropTable(
                name: "multi_account_sweep_rules");

            migrationBuilder.DropTable(
                name: "murabaha_financing_facilities");

            migrationBuilder.DropTable(
                name: "nostro_mirror_reconciliation_items");

            migrationBuilder.DropTable(
                name: "payment_instrument_stock_books");

            migrationBuilder.DropTable(
                name: "payment_instruments");

            migrationBuilder.DropTable(
                name: "qualitative_judgment_records");

            migrationBuilder.DropTable(
                name: "quard_financing_facilities");

            migrationBuilder.DropTable(
                name: "quard_part_settlement_records");

            migrationBuilder.DropTable(
                name: "quard_repayment_schedule_items");

            migrationBuilder.DropTable(
                name: "quard_tranches");

            migrationBuilder.DropTable(
                name: "reconciliation_aging_items");

            migrationBuilder.DropTable(
                name: "regulatory_knowledge_documents");

            migrationBuilder.DropTable(
                name: "remittance_cash_incentives");

            migrationBuilder.DropTable(
                name: "remittance_instruments");

            migrationBuilder.DropTable(
                name: "remittance_stop_payment_journals");

            migrationBuilder.DropTable(
                name: "rtgs_transactions");

            migrationBuilder.DropTable(
                name: "security_deposit_receipts");

            migrationBuilder.DropTable(
                name: "security_stationery_inventory");

            migrationBuilder.DropTable(
                name: "settlement_reconciliation_batches");

            migrationBuilder.DropTable(
                name: "shariah_tawidh_charity_funds");

            migrationBuilder.DropTable(
                name: "specimen_signatures");

            migrationBuilder.DropTable(
                name: "standing_instructions");

            migrationBuilder.DropTable(
                name: "statutory_certificate_issuances");

            migrationBuilder.DropTable(
                name: "statutory_report_archives");

            migrationBuilder.DropTable(
                name: "statutory_reserve_assessments");

            migrationBuilder.DropTable(
                name: "sweep_account_rules");

            migrationBuilder.DropTable(
                name: "system_user_manual_topics");

            migrationBuilder.DropTable(
                name: "system_user_profiles");

            migrationBuilder.DropTable(
                name: "tbml_alert_records");

            migrationBuilder.DropTable(
                name: "tbml_price_benchmarks");

            migrationBuilder.DropTable(
                name: "tbml_semantic_assessments");

            migrationBuilder.DropTable(
                name: "telegraphic_transfers");

            migrationBuilder.DropTable(
                name: "teller_drawers");

            migrationBuilder.DropTable(
                name: "temporary_authority_delegations");

            migrationBuilder.DropTable(
                name: "term_deposit_contracts");

            migrationBuilder.DropTable(
                name: "term_loan_part_settlement_records");

            migrationBuilder.DropTable(
                name: "term_loan_repayment_schedules");

            migrationBuilder.DropTable(
                name: "term_loan_repricing_records");

            migrationBuilder.DropTable(
                name: "term_loan_tranches");

            migrationBuilder.DropTable(
                name: "trade_advance_import_payments");

            migrationBuilder.DropTable(
                name: "trade_b2b_document_receipts");

            migrationBuilder.DropTable(
                name: "trade_b2b_history_entries");

            migrationBuilder.DropTable(
                name: "trade_common_clauses");

            migrationBuilder.DropTable(
                name: "trade_customs_bills_of_entry");

            migrationBuilder.DropTable(
                name: "trade_exp_regulatory_trackings");

            migrationBuilder.DropTable(
                name: "trade_export_bills");

            migrationBuilder.DropTable(
                name: "trade_export_proceeds_distributions");

            migrationBuilder.DropTable(
                name: "trade_import_bills");

            migrationBuilder.DropTable(
                name: "trade_inward_collections");

            migrationBuilder.DropTable(
                name: "trade_lc_amendments");

            migrationBuilder.DropTable(
                name: "trade_packing_credit_facilities");

            migrationBuilder.DropTable(
                name: "trade_post_import_loans");

            migrationBuilder.DropTable(
                name: "trade_proceeds_realization_certificates");

            migrationBuilder.DropTable(
                name: "trade_shipping_guarantees");

            migrationBuilder.DropTable(
                name: "trade_transaction_profiles");

            migrationBuilder.DropTable(
                name: "training_simulation_sessions");

            migrationBuilder.DropTable(
                name: "transaction_anomalies");

            migrationBuilder.DropTable(
                name: "transaction_doa_overrides");

            migrationBuilder.DropTable(
                name: "treasury_deals");

            migrationBuilder.DropTable(
                name: "treasury_limit_profiles");

            migrationBuilder.DropTable(
                name: "treasury_securities");

            migrationBuilder.DropTable(
                name: "unclaimed_deposit_items");

            migrationBuilder.DropTable(
                name: "user_active_sessions");

            migrationBuilder.DropTable(
                name: "user_doa_profiles");

            migrationBuilder.DropTable(
                name: "user_password_credentials");

            migrationBuilder.DropTable(
                name: "user_sessions");

            migrationBuilder.DropTable(
                name: "vessel_tracking_records");

            migrationBuilder.DropTable(
                name: "voucher_entries");

            migrationBuilder.DropTable(
                name: "bank_guarantees");

            migrationBuilder.DropTable(
                name: "bulk_corporate_batches");

            migrationBuilder.DropTable(
                name: "cfrc_reconciliation_batches");

            migrationBuilder.DropTable(
                name: "cheque_books");

            migrationBuilder.DropTable(
                name: "dps_accounts");

            migrationBuilder.DropTable(
                name: "quard_loan_facilities");

            migrationBuilder.DropTable(
                name: "fixed_term_loan_facilities");

            migrationBuilder.DropTable(
                name: "trade_b2b_lcs");

            migrationBuilder.DropTable(
                name: "trade_documentary_credits");

            migrationBuilder.DropTable(
                name: "financial_vouchers");
        }
    }
}

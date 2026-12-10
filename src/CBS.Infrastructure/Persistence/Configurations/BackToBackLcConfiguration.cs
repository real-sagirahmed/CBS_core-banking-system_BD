using System.Text.Json;
using CBS.Domain.TradeFinance;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

// ARCHITECTURAL INTENT:
// EF Core Configuration for Module 5.5 (Back-to-Back LC), Document Receive Register,
// Transaction History Remarks, and Standard Common Clauses Library (BRPD Circular 12, Clause 5.5.1).
public class BackToBackLcConfiguration : IEntityTypeConfiguration<BackToBackLc>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public void Configure(EntityTypeBuilder<BackToBackLc> builder)
    {
        builder.ToTable("trade_b2b_lcs");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("b2b_lc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.MasterLcNumber)
            .HasColumnName("master_lc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.IsLocalBackToBack)
            .HasColumnName("is_local_b2b")
            .IsRequired();

        builder.Property(b => b.ProformaInvoiceNumber)
            .HasColumnName("pi_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.ProformaInvoiceDate)
            .HasColumnName("pi_date")
            .IsRequired();

        builder.Property(b => b.MerchantInvoiceNumber)
            .HasColumnName("mi_number")
            .HasMaxLength(64);

        builder.Property(b => b.BuyerSellerInfo)
            .HasColumnName("buyer_seller_info")
            .HasMaxLength(500);

        builder.Property(b => b.SupplierBeneficiaryName)
            .HasColumnName("supplier_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.SupplierBeneficiaryCountry)
            .HasColumnName("supplier_country")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(b => b.AdvisingBankBic)
            .HasColumnName("advising_bank_bic")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.AdvisingBankName)
            .HasColumnName("advising_bank_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.AdviseThroughBankBic)
            .HasColumnName("advise_through_bank_bic")
            .HasMaxLength(20);

        builder.Property(b => b.LcafNumber)
            .HasColumnName("lcaf_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.ImpFormNumber)
            .HasColumnName("imp_form_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.InsuranceCoverNoteNumber)
            .HasColumnName("insurance_cover_note")
            .HasMaxLength(64);

        builder.Property(b => b.InsuranceCompanyName)
            .HasColumnName("insurance_company_name")
            .HasMaxLength(150);

        builder.Property(b => b.RequiresPsi)
            .HasColumnName("requires_psi")
            .IsRequired();

        builder.Property(b => b.PsiCompanyName)
            .HasColumnName("psi_company_name")
            .HasMaxLength(150);

        builder.Property(b => b.PortOfLoading)
            .HasColumnName("port_of_loading")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.PortOfDischarge)
            .HasColumnName("port_of_discharge")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.PartialShipmentAllowed)
            .HasColumnName("partial_shipment_allowed")
            .IsRequired();

        builder.Property(b => b.TransshipmentAllowed)
            .HasColumnName("transshipment_allowed")
            .IsRequired();

        builder.Property(b => b.Incoterm)
            .HasConversion<string>()
            .HasColumnName("incoterm")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.ConfirmationInstruction)
            .HasColumnName("confirmation_instruction")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(b => b.PaymentInstruction)
            .HasColumnName("payment_instruction")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.TenorType)
            .HasConversion<string>()
            .HasColumnName("tenor_type")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.UsanceDays)
            .HasColumnName("usance_days")
            .IsRequired();

        builder.Property(b => b.DraftBillTenorDays)
            .HasColumnName("draft_bill_tenor_days")
            .IsRequired();

        builder.Property(b => b.TolerancePercentage)
            .HasColumnName("tolerance_percentage")
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(b => b.Amount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("amount_json")
            .IsRequired();

        builder.Property(b => b.CashMarginAmount)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Money>(v, JsonOptions)!)
            .HasColumnName("cash_margin_amount_json")
            .IsRequired();

        builder.Property(b => b.CustomerFacilityLimit)
            .HasColumnName("customer_facility_limit")
            .HasPrecision(18, 2);

        builder.Property(b => b.ChargeTier)
            .HasConversion<string>()
            .HasColumnName("charge_tier")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.CommissionAmount)
            .HasColumnName("commission_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.VatAmount)
            .HasColumnName("vat_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.ServiceBuyingCommissionAmount)
            .HasColumnName("service_buying_commission")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.DiscountClause)
            .HasColumnName("discount_clause")
            .HasMaxLength(250);

        builder.Property(b => b.BbApprovalReference)
            .HasColumnName("bb_approval_ref")
            .HasMaxLength(100);

        builder.Property(b => b.IssueDate)
            .HasColumnName("issue_date")
            .IsRequired();

        builder.Property(b => b.ShipmentDate)
            .HasColumnName("shipment_date")
            .IsRequired();

        builder.Property(b => b.ExpiryDate)
            .HasColumnName("expiry_date")
            .IsRequired();

        builder.Property(b => b.GoodsDescription)
            .HasColumnName("goods_description")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(b => b.HsCode)
            .HasColumnName("hs_code")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(b => b.StandardClausesText)
            .HasColumnName("standard_clauses_text")
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(b => b.SpecialInstructions)
            .HasColumnName("special_instructions")
            .HasMaxLength(1000);

        builder.Property(b => b.SwiftMt700Text)
            .HasColumnName("swift_mt700_text")
            .HasMaxLength(4000);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(b => b.OperativeAccountNumber)
            .HasColumnName("operative_account_number")
            .HasMaxLength(32);

        builder.Property(b => b.BranchCode)
            .HasColumnName("branch_code")
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(b => b.MakerUserId)
            .HasColumnName("maker_user_id")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(b => b.IssuanceVoucherNumber)
            .HasColumnName("issuance_voucher_number")
            .HasMaxLength(64);

        builder.Property(b => b.ClosureVoucherNumber)
            .HasColumnName("closure_voucher_number")
            .HasMaxLength(64);

        builder.Property(b => b.IssuedAtUtc)
            .HasColumnName("issued_at_utc")
            .IsRequired();

        builder.Property(b => b.ClosedAtUtc)
            .HasColumnName("closed_at_utc");

        builder.HasMany(b => b.DocumentReceipts)
            .WithOne()
            .HasForeignKey(d => d.B2bLcNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(b => b.DocumentReceipts)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(b => b.HistoryEntries)
            .WithOne()
            .HasForeignKey(h => h.B2bLcNumber)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(b => b.HistoryEntries)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(b => b.MasterLcNumber);
        builder.HasIndex(b => b.Status);
    }
}

public class BackToBackDocumentReceiptConfiguration : IEntityTypeConfiguration<BackToBackDocumentReceipt>
{
    public void Configure(EntityTypeBuilder<BackToBackDocumentReceipt> builder)
    {
        builder.ToTable("trade_b2b_document_receipts");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasColumnName("receipt_id")
            .ValueGeneratedNever();

        builder.Property(d => d.B2bLcNumber)
            .HasColumnName("b2b_lc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(d => d.DocumentRefNumber)
            .HasColumnName("document_ref_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(d => d.DocumentReceivedDate)
            .HasColumnName("document_received_date")
            .IsRequired();

        builder.Property(d => d.AcceptanceDate)
            .HasColumnName("acceptance_date");

        builder.Property(d => d.MaturityDate)
            .HasColumnName("maturity_date")
            .IsRequired();

        builder.Property(d => d.BillAmount)
            .HasColumnName("bill_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(d => d.DiscrepancyDetails)
            .HasColumnName("discrepancy_details")
            .HasMaxLength(500);

        builder.Property(d => d.Remarks)
            .HasColumnName("remarks")
            .HasMaxLength(500);

        builder.Property(d => d.RecordedByUserId)
            .HasColumnName("recorded_by_user_id")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(d => d.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(d => d.B2bLcNumber);
    }
}

public class BackToBackHistoryEntryConfiguration : IEntityTypeConfiguration<BackToBackHistoryEntry>
{
    public void Configure(EntityTypeBuilder<BackToBackHistoryEntry> builder)
    {
        builder.ToTable("trade_b2b_history_entries");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Id)
            .HasColumnName("history_id")
            .ValueGeneratedNever();

        builder.Property(h => h.B2bLcNumber)
            .HasColumnName("b2b_lc_number")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(h => h.EventType)
            .HasColumnName("event_type")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(h => h.Remarks)
            .HasColumnName("remarks")
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(h => h.SpecialInstruction)
            .HasColumnName("special_instruction")
            .HasMaxLength(1000);

        builder.Property(h => h.LinkedSgNumber)
            .HasColumnName("linked_sg_number")
            .HasMaxLength(64);

        builder.Property(h => h.ActorUserId)
            .HasColumnName("actor_user_id")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(h => h.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(h => h.B2bLcNumber);
    }
}

public class TradeCommonClauseConfiguration : IEntityTypeConfiguration<TradeCommonClause>
{
    public void Configure(EntityTypeBuilder<TradeCommonClause> builder)
    {
        builder.ToTable("trade_common_clauses");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("clause_id")
            .ValueGeneratedNever();

        builder.Property(c => c.ClauseCode)
            .HasColumnName("clause_code")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(c => c.Title)
            .HasColumnName("title")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(c => c.FullClauseText)
            .HasColumnName("full_clause_text")
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(c => c.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.HasIndex(c => c.ClauseCode).IsUnique();
    }
}

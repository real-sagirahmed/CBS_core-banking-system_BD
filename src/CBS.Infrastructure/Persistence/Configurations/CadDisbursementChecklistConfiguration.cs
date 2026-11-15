// ARCHITECTURAL INTENT: EF Core configuration for CadDisbursementChecklist entity
// Conforming to Bangladesh Bank BRPD Circular No. 12 (13 May 2024) Clauses 4.2.1, 4.2.3, 4.2.7.

using CBS.Domain.Enums;
using CBS.Domain.Lending.Term;
using CBS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CBS.Infrastructure.Persistence.Configurations;

public class CadDisbursementChecklistConfiguration : IEntityTypeConfiguration<CadDisbursementChecklist>
{
    public void Configure(EntityTypeBuilder<CadDisbursementChecklist> builder)
    {
        builder.ToTable("cad_disbursement_checklists");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").IsRequired();

        builder.Property(c => c.LoanAccountNumber)
            .HasConversion(v => v.Value, v => AccountNumber.From(v))
            .HasColumnName("loan_account_number")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(c => c.HasValidTradeLicense).HasColumnName("has_valid_trade_license").IsRequired();
        builder.Property(c => c.HasAuditedBalanceSheet).HasColumnName("has_audited_balance_sheet").IsRequired();
        builder.Property(c => c.HasTaxClearanceCertificate).HasColumnName("has_tax_clearance_certificate").IsRequired();
        builder.Property(c => c.HasLegalVettingReport).HasColumnName("has_legal_vetting_report").IsRequired();
        builder.Property(c => c.HasStatementOfAffairsCashFlow).HasColumnName("has_statement_of_affairs_cash_flow").IsRequired();
        builder.Property(c => c.HasCibClearance).HasColumnName("has_cib_clearance").IsRequired();

        builder.Property(c => c.AuthenticatedCollateralFsv)
            .HasConversion(v => v.Amount, v => Money.Bdt(v))
            .HasColumnName("authenticated_collateral_fsv_bdt")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.ValuationSurveyorCompany)
            .HasColumnName("valuation_surveyor_company")
            .HasMaxLength(128);

        builder.Property(c => c.ValuationDate).HasColumnName("valuation_date");

        builder.Property(c => c.Status)
            .HasConversion<string>()
            .HasColumnName("status")
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(c => c.CadOfficerUserId)
            .HasColumnName("cad_officer_user_id")
            .HasMaxLength(64);

        builder.Property(c => c.VettedAtUtc).HasColumnName("vetted_at_utc");
        builder.Property(c => c.VettingRemarks).HasColumnName("vetting_remarks").HasMaxLength(500);

        builder.HasIndex(c => c.LoanAccountNumber).IsUnique();
        builder.HasIndex(c => c.Status);
    }
}

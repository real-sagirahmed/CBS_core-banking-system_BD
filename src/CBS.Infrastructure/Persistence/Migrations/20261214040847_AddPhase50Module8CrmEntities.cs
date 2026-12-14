using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CBS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase50Module8CrmEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomerPhotoArtefacts",
                columns: table => new
                {
                    ArtefactId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    AccountNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    SignatoryName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    StorageMediaType = table.Column<int>(type: "integer", nullable: false),
                    StorageUri = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    CompressedSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    ChecksumSha256 = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    CapturedByUserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CapturedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerPhotoArtefacts", x => x.ArtefactId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerProfessionProfiles",
                columns: table => new
                {
                    ProfileId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ProfessionName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    BbSectorCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    EmployerOrBusinessName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    AddressLine = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    PostalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    District = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CountryCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    DocumentStorageUri = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    LastVerifiedDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerProfessionProfiles", x => x.ProfileId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerProfileChangeLogs",
                columns: table => new
                {
                    ChangeLogId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    FieldName = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    PreviousValue = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    NewValue = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Reason = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    ModifiedByUserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ApprovedByCheckerId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    WorkstationIp = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ChangedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerProfileChangeLogs", x => x.ChangeLogId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerRelationshipLinks",
                columns: table => new
                {
                    LinkId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    PrimaryCifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    RelatedCifOrPersonId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    RelatedPartyName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    RelatedPartyNid = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    RelationshipType = table.Column<int>(type: "integer", nullable: false),
                    AccountNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    ShareOrAllocationPercent = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerRelationshipLinks", x => x.LinkId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerSourceOfFundsRecords",
                columns: table => new
                {
                    RecordId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SerialNumber = table.Column<int>(type: "integer", nullable: false),
                    SourceType = table.Column<int>(type: "integer", nullable: false),
                    MonthlyInflowBdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MonthlyOutflowBdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DeclaredAssetsValueBdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DeclaredLiabilitiesValueBdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DocumentStorageUri = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    LastVerificationDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerSourceOfFundsRecords", x => x.RecordId);
                });

            migrationBuilder.CreateTable(
                name: "CustomerTaxAndDutyProfiles",
                columns: table => new
                {
                    ProfileId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DutyType = table.Column<int>(type: "integer", nullable: false),
                    RegistrationNumber = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    IssueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TaxCircle = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    TaxZone = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    LastAssessmentYear = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    LastReturnSubmissionDate = table.Column<DateOnly>(type: "date", nullable: true),
                    DocumentStorageUri = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    StorageMediaType = table.Column<int>(type: "integer", nullable: false),
                    LastVerifiedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerTaxAndDutyProfiles", x => x.ProfileId);
                });

            migrationBuilder.CreateTable(
                name: "EnterpriseFinancialAndFactoryProfiles",
                columns: table => new
                {
                    ProfileId = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CorporateCifNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    EnterpriseScale = table.Column<int>(type: "integer", nullable: false),
                    BusinessSectorCategory = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    FactoryAddressLine = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    FactoryThanaUpazila = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    FactoryDistrict = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    FactoryPostalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FactoryCountryCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    LandlineOrIptspNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    BusinessOtpMobile = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    BusinessOtpEmail = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    FixedAssetsLandBuildingBdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FixedAssetsOtherBdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    OperatingProfitBdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    NetProfitBdt = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FinancialYear = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CrgScore = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    ExternalCreditRating = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    DocumentStorageUri = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    LastUpdatedDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnterpriseFinancialAndFactoryProfiles", x => x.ProfileId);
                });

            migrationBuilder.CreateTable(
                name: "SignatureViewAuditLogs",
                columns: table => new
                {
                    LogId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    AccountNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CustomerCif = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SignatureId = table.Column<Guid>(type: "uuid", nullable: true),
                    ViewedByUserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    BranchCode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SourceWorkstationIp = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    WorkstationId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ViewedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignatureViewAuditLogs", x => x.LogId);
                });

            migrationBuilder.CreateTable(
                name: "TransactionBearerRecords",
                columns: table => new
                {
                    BearerId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    AccountNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CustomerCif = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    BearerName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    PhotoIdType = table.Column<int>(type: "integer", nullable: false),
                    PhotoIdNumber = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    BearerAddress = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    MobileNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Relationship = table.Column<int>(type: "integer", nullable: false),
                    DocumentStorageUri = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    TransactionReference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    RecordedByUserId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    RecordedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionBearerRecords", x => x.BearerId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPhotoArtefacts_AccountNumber",
                table: "CustomerPhotoArtefacts",
                column: "AccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPhotoArtefacts_CifNumber",
                table: "CustomerPhotoArtefacts",
                column: "CifNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProfessionProfiles_CifNumber",
                table: "CustomerProfessionProfiles",
                column: "CifNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerProfileChangeLogs_CifNumber",
                table: "CustomerProfileChangeLogs",
                column: "CifNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerRelationshipLinks_AccountNumber",
                table: "CustomerRelationshipLinks",
                column: "AccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerRelationshipLinks_PrimaryCifNumber",
                table: "CustomerRelationshipLinks",
                column: "PrimaryCifNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerSourceOfFundsRecords_CifNumber",
                table: "CustomerSourceOfFundsRecords",
                column: "CifNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerTaxAndDutyProfiles_CifNumber_DutyType",
                table: "CustomerTaxAndDutyProfiles",
                columns: new[] { "CifNumber", "DutyType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EnterpriseFinancialAndFactoryProfiles_CorporateCifNumber",
                table: "EnterpriseFinancialAndFactoryProfiles",
                column: "CorporateCifNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SignatureViewAuditLogs_AccountNumber",
                table: "SignatureViewAuditLogs",
                column: "AccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_SignatureViewAuditLogs_ViewedAtUtc",
                table: "SignatureViewAuditLogs",
                column: "ViewedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionBearerRecords_AccountNumber",
                table: "TransactionBearerRecords",
                column: "AccountNumber");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionBearerRecords_PhotoIdNumber",
                table: "TransactionBearerRecords",
                column: "PhotoIdNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerPhotoArtefacts");

            migrationBuilder.DropTable(
                name: "CustomerProfessionProfiles");

            migrationBuilder.DropTable(
                name: "CustomerProfileChangeLogs");

            migrationBuilder.DropTable(
                name: "CustomerRelationshipLinks");

            migrationBuilder.DropTable(
                name: "CustomerSourceOfFundsRecords");

            migrationBuilder.DropTable(
                name: "CustomerTaxAndDutyProfiles");

            migrationBuilder.DropTable(
                name: "EnterpriseFinancialAndFactoryProfiles");

            migrationBuilder.DropTable(
                name: "SignatureViewAuditLogs");

            migrationBuilder.DropTable(
                name: "TransactionBearerRecords");
        }
    }
}

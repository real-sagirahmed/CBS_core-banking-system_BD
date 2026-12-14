using CBS.Domain.Customers;
using CBS.Domain.Enums;
using CBS.Domain.ValueObjects;
using Xunit;

namespace CBS.Domain.UnitTests.Customers;

public sealed class Module8CrmTests
{
    [Fact]
    public void CustomerCddExtendedProfiles_ShouldStoreTaxProfessionSourceOfFundsAndEnterpriseDetails()
    {
        var tax = new CustomerTaxAndDutyProfile(
            "TAX-CIF001-VATBIN", "CIF001", GovtDutyRegistrationType.VatBin, "BIN-00112233",
            new DateOnly(2024, 1, 15), "Circle-04", "Dhaka-North", "2025-2026",
            new DateOnly(2025, 11, 20), "vault://kyc/tin-001.pdf", ArtefactStorageMediaType.OnPremObjectVault);

        Assert.Equal("BIN-00112233", tax.RegistrationNumber);
        Assert.Equal(GovtDutyRegistrationType.VatBin, tax.DutyType);

        var prof = new CustomerProfessionProfile(
            "PROF-CIF001", "CIF001", "Software Architect", "901001", "Dhaka FinTech Ltd",
            "Plot 12, Gulshan Ave", "1212", "Dhaka", "BGD");
        Assert.Equal("901001", prof.BbSectorCode);

        var sof = new CustomerSourceOfFundsRecord(
            "SOF-CIF001-1", "CIF001", 1, SourceOfFundsType.Salary,
            250000m, 80000m, 5000000m, 500000m);
        Assert.Equal(250000m, sof.MonthlyInflowBdt);

        var ent = new EnterpriseFinancialAndFactoryProfile(
            "ENT-CORP01", "CORP01", EnterpriseScaleType.Medium, "RMG Manufacturing",
            "BSCIC Industrial Plot 44", "Savar", "Dhaka", "1340", "BGD",
            "02-88776655", "01711223344", "otp@rmgfactory.bd",
            45000000m, 12000000m, 8500000m, 6200000m, "FY2025-2026", 78.5m, "AA-");
        Assert.Equal("AA-", ent.ExternalCreditRating);
        Assert.Equal(45000000m, ent.FixedAssetsLandBuildingBdt);
    }

    [Fact]
    public void CustomerRelationshipLink_SelfLinkOrInvalidShare_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            new CustomerRelationshipLink(
                "REL-1", "CIF001", "CIF001", "Self Test", null,
                CustomerRelationshipType.Introducer));

        Assert.Throws<ArgumentException>(() =>
            new CustomerRelationshipLink(
                "REL-2", "CIF001", "CIF002", "Nominee One", "1990123456",
                CustomerRelationshipType.Nominee, "1010000001235", 120m));

        var validNominee = new CustomerRelationshipLink(
            "REL-3", "CIF001", "NOM-01", "Nominee Valid", "1990123456",
            CustomerRelationshipType.Nominee, "1010000001235", 60m);
        Assert.True(validNominee.IsActive);
        validNominee.Deactivate();
        Assert.False(validNominee.IsActive);
    }

    [Fact]
    public void TransactionBearerRecord_ShouldValidateMandatoryPhotoIdAndMobile()
    {
        Assert.Throws<ArgumentException>(() =>
            new TransactionBearerRecord(
                "BRR-1", "1010000001235", "CIF001", "Karim Bearer",
                IdentificationDocumentType.SmartNid, "", "Mirpur, Dhaka", "01711009988",
                BearerRelationshipType.Employee, "TELLER01"));

        Assert.Throws<ArgumentException>(() =>
            new TransactionBearerRecord(
                "BRR-2", "1010000001235", "CIF001", "Karim Bearer",
                IdentificationDocumentType.SmartNid, "1234567890", "Mirpur, Dhaka", "",
                BearerRelationshipType.Employee, "TELLER01"));

        var bearer = new TransactionBearerRecord(
            "BRR-3", "1010000001235", "CIF001", "Karim Bearer",
            IdentificationDocumentType.SmartNid, "1234567890", "Mirpur, Dhaka", "01711009988",
            BearerRelationshipType.Employee, "TELLER01", "vault://bearers/nid-123.jpg", "CHQ-8899");
        Assert.Equal("1234567890", bearer.PhotoIdNumber);
        Assert.Equal(BearerRelationshipType.Employee, bearer.Relationship);
    }

    [Fact]
    public void Customer_DeceasedStatus_ShouldPreventReactivation()
    {
        var addr = new Address("House 10, Road 5", "Gulshan", "Dhaka", "1212", "BGD");
        var customer = new Customer(
            new CifNumber("CIF001"),
            CustomerType.Individual,
            "Kamal Hasan",
            new DateOnly(1985, 5, 10),
            "M",
            "Rahim Hasan",
            "Salma Begum",
            addr,
            addr,
            "01711223344",
            "901001");

        customer.UpdateContactAndStatus(null, "kamal@example.bd", null, CustomerLifecycleStatus.Deceased);
        Assert.Equal(CustomerLifecycleStatus.Deceased, customer.Status);
        Assert.False(customer.IsActive);

        Assert.Throws<InvalidOperationException>(() =>
            customer.UpdateContactAndStatus(null, null, null, CustomerLifecycleStatus.Active));
    }

    [Fact]
    public void SignatureViewAuditLog_AndPhotoArtefact_ShouldCaptureWorkstationMetadata()
    {
        var photo = new CustomerPhotoArtefact(
            "PHO-1", "CIF001", "1010000001235", "Kamal Hasan",
            ArtefactStorageMediaType.EncryptedDatabaseBlob, "db://photos/pho-1.webp",
            24576, "ABC123DEF456", "KYC01");
        Assert.Equal(24576, photo.CompressedSizeBytes);

        var sigLog = new SignatureViewAuditLog(
            "SIGV-1", "1010000001235", "CIF001", Guid.NewGuid(),
            "TELLER-09", "001", "10.20.30.40", "WS-DHK-09");
        Assert.Equal("10.20.30.40", sigLog.SourceWorkstationIp);
        Assert.Equal("WS-DHK-09", sigLog.WorkstationId);
    }

    [Fact]
    public void CustomerProfileChangeLog_ShouldPreserveImmutableFieldDelta()
    {
        var log = new CustomerProfileChangeLog(
            "CHG-1", "CIF001", CustomerChangeCategory.ContactInfo,
            "MobileNumber", "01711000000", "01811999999",
            "Customer lost SIM card and verified via NID", "MAKER01", "CHECKER01", "10.1.2.3");

        Assert.Equal("01711000000", log.PreviousValue);
        Assert.Equal("01811999999", log.NewValue);
        Assert.Equal("CHECKER01", log.ApprovedByCheckerId);
    }
}

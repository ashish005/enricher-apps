using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record LicenseTypeCatalogItem(
    string Name
);

internal sealed record DocumentTypeCatalogItem(
    string Code,
    string Name,
    DocumentCategory Category,
    bool Required,
    VerificationMethod VerificationMethod,
    string? ValidationPattern
);

internal sealed record CertificateTypeCatalogItem(
    string CertName,
    string Authority,
    string HeadName,
    int Months,
    bool IsDocumentRequired
);

internal sealed record InsuranceCompanyCatalogItem(
    string Name
);

internal sealed record CountryCatalogItem(
    string CountryCode,
    string CountryName,
    LicenseTypeCatalogItem[] LicenseTypes,
    DocumentTypeCatalogItem[] Documents,
    CertificateTypeCatalogItem[] Certificates,
    InsuranceCompanyCatalogItem[] Insurers
);

internal static class CountryCatalog
{
    internal static readonly CountryCatalogItem[] Countries =
    [
        new(
            "IN",
            "India",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Motorcycle Without Gear (MCWG)"),
                new("Motorcycle With Gear (MCWOG)"),
                new("Light Motor Vehicle (LMV)"),
                new("Transport Vehicle (Commercial)"),
                new("Heavy Motor Vehicle (HMV)"),
                new("Heavy Passenger Motor Vehicle (HPMV)"),
                new("Heavy Goods Motor Vehicle (HGMV)"),
                new("Invalid Carriage"),
                new("Road Roller"),
                new("Motor Vehicle of Specified Description"),
            },
            Documents: new DocumentTypeCatalogItem[]
            {
                new("NATIONAL_ID", "Aadhaar Card", DocumentCategory.IdentityProof, true, VerificationMethod.ApiLookup, "^[0-9]{12}$"),
                new("PAN_CARD", "PAN Card", DocumentCategory.IdentityProof, true, VerificationMethod.ApiLookup, "^[A-Z]{5}[0-9]{4}[A-Z]{1}$"),
                new("PASSPORT", "Passport", DocumentCategory.IdentityProof, false, VerificationMethod.ApiLookup, "^[A-PR-WYa-pr-wy][0-9]{7}$"),
                new("DRIVING_LICENCE", "Driving Licence", DocumentCategory.DrivingLicense, true, VerificationMethod.ApiLookup, "^[A-Z]{2}[0-9]{13}$"),
                new("VOTER_ID", "Voter ID Card", DocumentCategory.IdentityProof, false, VerificationMethod.ManualReview, null),
                new("ADDRESS_PROOF", "Utility Bill (Electricity/Water/Gas)", DocumentCategory.AddressProof, true, VerificationMethod.ManualReview, null),
                new("BANK_STATEMENT", "Bank Statement", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("RENTAL_AGREEMENT", "Rental Agreement", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("VEHICLE_RC", "Vehicle Registration Certificate", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("VEHICLE_INSURANCE", "Vehicle Insurance Policy", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("PUC_CERTIFICATE", "Pollution Under Control Certificate", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("PERMIT", "Vehicle Permit", DocumentCategory.VehicleRelated, false, VerificationMethod.ApiLookup, null),
                new("FITNESS_CERTIFICATE", "Fitness Certificate", DocumentCategory.VehicleRelated, false, VerificationMethod.ApiLookup, null),
                new("PHOTOGRAPH", "Passport Size Photograph", DocumentCategory.Photograph, true, VerificationMethod.ManualReview, null),
                new("SIGNATURE", "Specimen Signature", DocumentCategory.Photograph, true, VerificationMethod.ManualReview, null),
            },
            Certificates: new CertificateTypeCatalogItem[]
            {
                new("Pollution Under Control (PUC)", "RTO / Authorized PUC Center", "PUC Check", 6, true),
                new("Fitness Certificate", "RTO", "Fitness Inspection", 12, true),
                new("Registration Certificate (RC)", "RTO", "Registration Check", 5, true),
                new("Permit Renewal", "RTO / State Transport Authority", "Permit Check", 12, false),
                new("Insurance Validity", "Insurance Company / IRDAI", "Insurance Check", 12, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("ICICI Lombard"),
                new("HDFC Ergo"),
                new("Bajaj Allianz"),
                new("New India Assurance"),
                new("National Insurance"),
                new("Oriental Insurance"),
                new("United India Insurance"),
                new("Reliance General"),
                new("SBI General"),
                new("Tata AIG"),
                new("Cholamandalam MS"),
                new("Go Digit"),
                new("Acko"),
                new("Kotak Mahindra General"),
                new("Universal Sompo"),
            }),
        new(
            "US",
            "United States",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Class D (Standard Operator)"),
                new("Class M (Motorcycle)"),
                new("Class A (Combination Vehicle)"),
                new("Class B (Heavy Straight Vehicle)"),
                new("Class C (Small Commercial)"),
                new("CDL Class A"),
                new("CDL Class B"),
                new("CDL Class C"),
                new("Motorcycle Endorsement"),
                new("School Bus Endorsement"),
                new("Passenger Endorsement"),
                new("HazMat Endorsement"),
                new("Tanker Endorsement"),
                new("Double/Triple Trailer Endorsement"),
            },
            Documents: new DocumentTypeCatalogItem[]
            {
                new("SSN_CARD", "Social Security Card", DocumentCategory.IdentityProof, true, VerificationMethod.ManualReview, "^[0-9]{3}-[0-9]{2}-[0-9]{4}$"),
                new("DRIVING_LICENCE", "State Driving License", DocumentCategory.DrivingLicense, true, VerificationMethod.ApiLookup, null),
                new("PASSPORT", "US Passport", DocumentCategory.IdentityProof, false, VerificationMethod.ApiLookup, null),
                new("STATE_ID", "State ID Card", DocumentCategory.IdentityProof, false, VerificationMethod.ManualReview, null),
                new("BIRTH_CERTIFICATE", "Birth Certificate", DocumentCategory.IdentityProof, false, VerificationMethod.ManualReview, null),
                new("ADDRESS_PROOF", "Utility Bill", DocumentCategory.AddressProof, true, VerificationMethod.ManualReview, null),
                new("BANK_STATEMENT", "Bank Statement", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("LEASE_AGREEMENT", "Lease/Rental Agreement", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("VEHICLE_REGISTRATION", "Vehicle Registration", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("VEHICLE_INSURANCE", "Vehicle Insurance Card", DocumentCategory.VehicleRelated, true, VerificationMethod.ManualReview, null),
                new("VEHICLE_INSPECTION", "Vehicle Inspection Certificate", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("EMISSIONS_TEST", "Emissions Test Certificate", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("COMMERCIAL_INSURANCE", "Commercial Vehicle Insurance", DocumentCategory.VehicleRelated, false, VerificationMethod.ManualReview, null),
                new("DOT_MEDICAL_CARD", "DOT Medical Examiner's Certificate", DocumentCategory.VehicleRelated, false, VerificationMethod.ManualReview, null),
                new("PHOTOGRAPH", "Passport Style Photo", DocumentCategory.Photograph, true, VerificationMethod.ManualReview, null),
            },
            Certificates: new CertificateTypeCatalogItem[]
            {
                new("Vehicle Safety Inspection", "State DMV / Authorized Station", "Safety Inspection", 12, true),
                new("Emissions Test", "State DMV / Authorized Station", "Emissions Test", 12, true),
                new("Commercial Vehicle Inspection", "State DOT / FMCSA", "DOT Inspection", 12, false),
                new("HazMat Vehicle Inspection", "FMCSA", "HazMat Inspection", 12, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("GEICO"),
                new("Progressive"),
                new("State Farm"),
                new("Allstate"),
                new("USAA"),
                new("Liberty Mutual"),
                new("Farmers"),
                new("Nationwide"),
                new("American Family"),
                new("Travelers"),
                new("Erie Insurance"),
                new("Auto-Owners"),
                new("The Hartford"),
                new("Amica"),
                new("MetLife"),
            }),
        new(
            "GB",
            "United Kingdom",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Category AM (Moped)"),
                new("Category A1 (Light Motorcycle)"),
                new("Category A2 (Medium Motorcycle)"),
                new("Category A (Unrestricted Motorcycle)"),
                new("Category B (Car)"),
                new("Category B+E (Car + Trailer)"),
                new("Category C1 (Medium Goods Vehicle)"),
                new("Category C (Large Goods Vehicle)"),
                new("Category C+E (Articulated Goods Vehicle)"),
                new("Category D1 (Minibus)"),
                new("Category D (Bus)"),
                new("Category D+E (Bus + Trailer)"),
                new("Category BE (Car + Trailer > 750kg)"),
                new("Category G (Road Roller)"),
                new("Category H (Tracked Vehicle)"),
                new("Category K (Mowing Machine)"),
                new("Category L (Electrically Propelled Vehicle)"),
                new("Category P (Moped - pre 2001)"),
                new("Category Q (2-Wheel Vehicle < 50cc)"),
            },
            Documents: new DocumentTypeCatalogItem[]
            {
                new("PASSPORT", "Passport", DocumentCategory.IdentityProof, true, VerificationMethod.ApiLookup, null),
                new("DRIVING_LICENCE", "UK Driving Licence", DocumentCategory.DrivingLicense, true, VerificationMethod.ApiLookup, null),
                new("BRP", "Biometric Residence Permit", DocumentCategory.IdentityProof, false, VerificationMethod.ApiLookup, null),
                new("NATIONAL_ID", "National Identity Card", DocumentCategory.IdentityProof, false, VerificationMethod.ManualReview, null),
                new("ADDRESS_PROOF", "Council Tax Bill", DocumentCategory.AddressProof, true, VerificationMethod.ManualReview, null),
                new("UTILITY_BILL", "Utility Bill (Gas/Electric/Water)", DocumentCategory.AddressProof, true, VerificationMethod.ManualReview, null),
                new("BANK_STATEMENT", "Bank Statement", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("MORTGAGE_STATEMENT", "Mortgage Statement", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("V5C", "Vehicle Registration Certificate (V5C)", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("MOT_CERTIFICATE", "MOT Certificate", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("VEHICLE_INSURANCE", "Vehicle Insurance Certificate", DocumentCategory.VehicleRelated, true, VerificationMethod.ManualReview, null),
                new("TAX_DISC", "Vehicle Tax Confirmation", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("HGV_OPERATOR_LICENCE", "HGV Operator Licence", DocumentCategory.VehicleRelated, false, VerificationMethod.ApiLookup, null),
                new("PSV_OPERATOR_LICENCE", "PSV Operator Licence", DocumentCategory.VehicleRelated, false, VerificationMethod.ApiLookup, null),
                new("PHOTOGRAPH", "Passport Style Photograph", DocumentCategory.Photograph, true, VerificationMethod.ManualReview, null),
            },
            Certificates: new CertificateTypeCatalogItem[]
            {
                new("MOT Test", "DVSA", "MOT Inspection", 12, true),
                new("HGV Annual Test", "DVSA", "HGV Test", 12, false),
                new("PSV Annual Test", "DVSA", "PSV Test", 12, false),
                new("Tachograph Inspection", "DVSA", "Tachograph Check", 24, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("Aviva"),
                new("Direct Line"),
                new("Admiral"),
                new("Churchill"),
                new("Hastings Direct"),
                new("LV="),
                new("More Than"),
                new("AXA"),
                new("RSA"),
                new("Ageas"),
                new("Esure"),
                new("Saga"),
                new("Co-op Insurance"),
                new("Tesco Bank"),
                new("John Lewis Finance"),
            }),
        new(
            "DE",
            "Germany",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Klasse AM (Mofa/Moped)"),
                new("Klasse A1 (Leichtkraftrad)"),
                new("Klasse A2 (Mittelgroßes Kraftrad)"),
                new("Klasse A (Kraftrad)"),
                new("Klasse B (PKW)"),
                new("Klasse BE (PKW mit Anhänger)"),
                new("Klasse C1 (LKW 3,5-7,5t)"),
                new("Klasse C (LKW >7,5t)"),
                new("Klasse CE (Zugmaschine + Anhänger)"),
                new("Klasse D1 (Kleinbus)"),
                new("Klasse D (Bus)"),
                new("Klasse DE (Bus mit Anhänger)"),
                new("Klasse T (Land-/Forstwirtschaft)"),
                new("Klasse L (Land-/Forstwirtschaftliche Zugmaschinen)"),
            },
            Documents: new DocumentTypeCatalogItem[]
            {
                new("NATIONAL_ID", "Personalausweis", DocumentCategory.IdentityProof, true, VerificationMethod.ApiLookup, null),
                new("DRIVING_LICENCE", "Führerschein", DocumentCategory.DrivingLicense, true, VerificationMethod.ApiLookup, null),
                new("PASSPORT", "Reisepass", DocumentCategory.IdentityProof, false, VerificationMethod.ApiLookup, null),
                new("RESIDENCE_PERMIT", "Aufenthaltstitel", DocumentCategory.IdentityProof, false, VerificationMethod.ApiLookup, null),
                new("ANMELDUNG", "Meldebescheinigung", DocumentCategory.AddressProof, true, VerificationMethod.ManualReview, null),
                new("UTILITY_BILL", "Nebenkostenabrechnung", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("BANK_STATEMENT", "Kontoauszug", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("Mietvertrag", "Mietvertrag", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("ZULASSUNG", "Zulassungsbescheinigung Teil I", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("ZULASSUNG_II", "Zulassungsbescheinigung Teil II", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("HU_BERICHT", "HU Prüfbericht (TÜV/DEKRA)", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("VERSICHERUNG", "eVB-Nummer / Versicherungsbestätigung", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("UMWELTPLAKETTE", "Umweltplakette", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("GUTACHTEN", "Fahrzeuggutachten", DocumentCategory.VehicleRelated, false, VerificationMethod.ManualReview, null),
                new("PHOTOGRAPH", "Biometrisches Passfoto", DocumentCategory.Photograph, true, VerificationMethod.ManualReview, null),
            },
            Certificates: new CertificateTypeCatalogItem[]
            {
                new("Hauptuntersuchung (HU)", "TÜV / DEKRA / GTÜ / KÜS", "HU Inspection", 24, true),
                new("Abgasuntersuchung (AU)", "TÜV / DEKRA / GTÜ / KÜS", "AU Emissions Test", 24, true),
                new("SP (Sicherheitsprüfung)", "TÜV / DEKRA", "SP Safety Check", 12, false),
                new("GSP (Gefahrgut-Sicherheitsprüfung)", "TÜV / DEKRA", "GSP Dangerous Goods", 12, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("Allianz"),
                new("AXA"),
                new("HUK-COBURG"),
                new("DEVK"),
                new("R+V Versicherung"),
                new("Generali"),
                new("Ergo"),
                new("Gothaer"),
                new("VHV"),
                new("Württembergische"),
                new("Signal Iduna"),
                new("Concordia"),
                new("Itzehoer"),
                new("Öffentliche Versicherungen"),
                new("Provinzial"),
            }),
        new(
            "FR",
            "France",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Permis AM (Cyclomoteur)"),
                new("Permis A1 (Moto légère)"),
                new("Permis A2 (Moto puissance moyenne)"),
                new("Permis A (Moto)"),
                new("Permis B (Voiture)"),
                new("Permis BE (Voiture + Remorque)"),
                new("Permis C1 (Poids lourd 3,5-7,5t)"),
                new("Permis C (Poids lourd >7,5t)"),
                new("Permis CE (Poids lourd + Remorque)"),
                new("Permis D1 (Minibus)"),
                new("Permis D (Autobus)"),
                new("Permis DE (Autobus + Remorque)"),
            },
            Documents: new DocumentTypeCatalogItem[]
            {
                new("NATIONAL_ID", "Carte d'identité", DocumentCategory.IdentityProof, true, VerificationMethod.ApiLookup, null),
                new("PASSPORT", "Passeport", DocumentCategory.IdentityProof, false, VerificationMethod.ApiLookup, null),
                new("DRIVING_LICENCE", "Permis de conduire", DocumentCategory.DrivingLicense, true, VerificationMethod.ApiLookup, null),
                new("TITRE_SEJOUR", "Titre de séjour", DocumentCategory.IdentityProof, false, VerificationMethod.ApiLookup, null),
                new("ADDRESS_PROOF", "Justificatif de domicile", DocumentCategory.AddressProof, true, VerificationMethod.ManualReview, null),
                new("TAX_NOTICE", "Avis d'imposition", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("BANK_STATEMENT", "Relevé bancaire", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("RENT_RECEIPT", "Quittance de loyer", DocumentCategory.AddressProof, false, VerificationMethod.ManualReview, null),
                new("CARTE_GRISE", "Certificat d'immatriculation (Carte grise)", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("CONTROLE_TECHNIQUE", "Contrôle technique", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("ASSURANCE", "Attestation d'assurance", DocumentCategory.VehicleRelated, true, VerificationMethod.ManualReview, null),
                new("CRIT_AIR", "Vignette Crit'Air", DocumentCategory.VehicleRelated, true, VerificationMethod.ApiLookup, null),
                new("CARTE_GRISE_BAR", "Carte grise barrée (vente)", DocumentCategory.VehicleRelated, false, VerificationMethod.ManualReview, null),
                new("PROCES_VERBAL", "Procès-verbal de réception", DocumentCategory.VehicleRelated, false, VerificationMethod.ManualReview, null),
                new("PHOTOGRAPH", "Photo d'identité", DocumentCategory.Photograph, true, VerificationMethod.ManualReview, null),
            },
            Certificates: new CertificateTypeCatalogItem[]
            {
                new("Contrôle Technique", "DEKRA / SGS / AutoSécurité / AutoControl", "Contrôle Technique Inspection", 24, true),
                new("Contrôle Pollution", "Centres agréés", "Pollution Check", 24, true),
                new("Contrôle Poids Lourds", "DREAL", "PL Inspection", 12, false),
                new("Contrôle Transport Matières Dangereuses", "DREAL", "TMD Inspection", 12, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("AXA"),
                new("MAIF"),
                new("MACIF"),
                new("Groupama"),
                new("Allianz"),
                new("Generali"),
                new("MMA"),
                new("Matmut"),
                new("GMF"),
                new("AG2R La Mondiale"),
                new("Covéa"),
                new("Pacifica"),
                new("Direct Assurance"),
                new("Eurofil"),
                new("Leocare"),
            }),
    ];

    internal static CountryCatalogItem GetByCode(string code)
    {
        return Countries.FirstOrDefault(c => c.CountryCode == code)!;
    }
}
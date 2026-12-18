using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record LicenseTypeCatalogItem(
    string Name,
    string Code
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
    string Code,
    string Authority,
    string HeadName,
    int Months,
    bool IsDocumentRequired
);

internal sealed record InsuranceCompanyCatalogItem(
    string Name,
    string Code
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
                new("Motorcycle Without Gear (MCWG)", "MCWG"),
                new("Motorcycle With Gear (MCWOG)", "MCWOG"),
                new("Light Motor Vehicle (LMV)", "LMV"),
                new("Transport Vehicle (Commercial)", "TRANSPORT"),
                new("Heavy Motor Vehicle (HMV)", "HMV"),
                new("Heavy Passenger Motor Vehicle (HPMV)", "HPMV"),
                new("Heavy Goods Motor Vehicle (HGMV)", "HGMV"),
                new("Invalid Carriage", "INVALID_CARRIAGE"),
                new("Road Roller", "ROAD_ROLLER"),
                new("Motor Vehicle of Specified Description", "MV_SPECIFIED_DESC"),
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
                new("Pollution Under Control (PUC)", "PUC", "RTO / Authorized PUC Center", "PUC Check", 6, true),
                new("Fitness Certificate", "FITNESS", "RTO", "Fitness Inspection", 12, true),
                new("Registration Certificate (RC)", "RC", "RTO", "Registration Check", 5, true),
                new("Permit Renewal", "PERMIT", "RTO / State Transport Authority", "Permit Check", 12, false),
                new("Insurance Validity", "INSURANCE", "Insurance Company / IRDAI", "Insurance Check", 12, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("ICICI Lombard", "ICICI_LOMBARD"),
                new("HDFC Ergo", "HDFC_ERGO"),
                new("Bajaj Allianz", "BAJAJ_ALLIANZ"),
                new("New India Assurance", "NEW_INDIA_ASSURANCE"),
                new("National Insurance", "NATIONAL_INSURANCE"),
                new("Oriental Insurance", "ORIENTAL_INSURANCE"),
                new("United India Insurance", "UNITED_INDIA_INSURANCE"),
                new("Reliance General", "RELIANCE_GENERAL"),
                new("SBI General", "SBI_GENERAL"),
                new("Tata AIG", "TATA_AIG"),
                new("Cholamandalam MS", "CHOLAMANDALAM_MS"),
                new("Go Digit", "GO_DIGIT"),
                new("Acko", "ACKO"),
                new("Kotak Mahindra General", "KOTAK_MAHINDRA"),
                new("Universal Sompo", "UNIVERSAL_SOMPO"),
            }),
        new(
            "US",
            "United States",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Class D (Standard Operator)", "CLASS_D"),
                new("Class M (Motorcycle)", "CLASS_M"),
                new("Class A (Combination Vehicle)", "CLASS_A"),
                new("Class B (Heavy Straight Vehicle)", "CLASS_B"),
                new("Class C (Small Commercial)", "CLASS_C"),
                new("CDL Class A", "CDL_A"),
                new("CDL Class B", "CDL_B"),
                new("CDL Class C", "CDL_C"),
                new("Motorcycle Endorsement", "ENDORSEMENT_MOTORCYCLE"),
                new("School Bus Endorsement", "ENDORSEMENT_SCHOOL_BUS"),
                new("Passenger Endorsement", "ENDORSEMENT_PASSENGER"),
                new("HazMat Endorsement", "ENDORSEMENT_HAZMAT"),
                new("Tanker Endorsement", "ENDORSEMENT_TANKER"),
                new("Double/Triple Trailer Endorsement", "ENDORSEMENT_DOUBLE_TRIPLE"),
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
                new("Vehicle Safety Inspection", "SAFETY_INSPECTION", "State DMV / Authorized Station", "Safety Inspection", 12, true),
                new("Emissions Test", "EMISSIONS_TEST", "State DMV / Authorized Station", "Emissions Test", 12, true),
                new("Commercial Vehicle Inspection", "CV_INSPECTION", "State DOT / FMCSA", "DOT Inspection", 12, false),
                new("HazMat Vehicle Inspection", "HAZMAT_INSPECTION", "FMCSA", "HazMat Inspection", 12, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("GEICO", "GEICO"),
                new("Progressive", "PROGRESSIVE"),
                new("State Farm", "STATE_FARM"),
                new("Allstate", "ALLSTATE"),
                new("USAA", "USAA"),
                new("Liberty Mutual", "LIBERTY_MUTUAL"),
                new("Farmers", "FARMERS"),
                new("Nationwide", "NATIONWIDE"),
                new("American Family", "AMERICAN_FAMILY"),
                new("Travelers", "TRAVELERS"),
                new("Erie Insurance", "ERIE_INSURANCE"),
                new("Auto-Owners", "AUTO_OWNERS"),
                new("The Hartford", "THE_HARTFORD"),
                new("Amica", "AMICA"),
                new("MetLife", "METLIFE"),
            }),
        new(
            "GB",
            "United Kingdom",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Category AM (Moped)", "CAT_AM"),
                new("Category A1 (Light Motorcycle)", "CAT_A1"),
                new("Category A2 (Medium Motorcycle)", "CAT_A2"),
                new("Category A (Unrestricted Motorcycle)", "CAT_A"),
                new("Category B (Car)", "CAT_B"),
                new("Category B+E (Car + Trailer)", "CAT_B_PLUS_E"),
                new("Category C1 (Medium Goods Vehicle)", "CAT_C1"),
                new("Category C (Large Goods Vehicle)", "CAT_C"),
                new("Category C+E (Articulated Goods Vehicle)", "CAT_C_PLUS_E"),
                new("Category D1 (Minibus)", "CAT_D1"),
                new("Category D (Bus)", "CAT_D"),
                new("Category D+E (Bus + Trailer)", "CAT_D_PLUS_E"),
                new("Category BE (Car + Trailer > 750kg)", "CAT_BE"),
                new("Category G (Road Roller)", "CAT_G"),
                new("Category H (Tracked Vehicle)", "CAT_H"),
                new("Category K (Mowing Machine)", "CAT_K"),
                new("Category L (Electrically Propelled Vehicle)", "CAT_L"),
                new("Category P (Moped - pre 2001)", "CAT_P"),
                new("Category Q (2-Wheel Vehicle < 50cc)", "CAT_Q"),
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
                new("MOT Test", "MOT_TEST", "DVSA", "MOT Inspection", 12, true),
                new("HGV Annual Test", "HGV_ANNUAL_TEST", "DVSA", "HGV Test", 12, false),
                new("PSV Annual Test", "PSV_ANNUAL_TEST", "DVSA", "PSV Test", 12, false),
                new("Tachograph Inspection", "TACHOGRAPH_INSPECTION", "DVSA", "Tachograph Check", 24, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("Aviva", "AVIVA"),
                new("Direct Line", "DIRECT_LINE"),
                new("Admiral", "ADMIRAL"),
                new("Churchill", "CHURCHILL"),
                new("Hastings Direct", "HASTINGS_DIRECT"),
                new("LV=", "LV_INSURANCE"),
                new("More Than", "MORE_THAN"),
                new("AXA", "AXA_GB"),
                new("RSA", "RSA"),
                new("Ageas", "AGEAS"),
                new("Esure", "ESURE"),
                new("Saga", "SAGA"),
                new("Co-op Insurance", "CO_OP_INSURANCE"),
                new("Tesco Bank", "TESCO_BANK"),
                new("John Lewis Finance", "JOHN_LEWIS_FINANCE"),
            }),
        new(
            "DE",
            "Germany",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Klasse AM (Mofa/Moped)", "KLASSE_AM"),
                new("Klasse A1 (Leichtkraftrad)", "KLASSE_A1"),
                new("Klasse A2 (Mittelgroßes Kraftrad)", "KLASSE_A2"),
                new("Klasse A (Kraftrad)", "KLASSE_A"),
                new("Klasse B (PKW)", "KLASSE_B"),
                new("Klasse BE (PKW mit Anhänger)", "KLASSE_BE"),
                new("Klasse C1 (LKW 3,5-7,5t)", "KLASSE_C1"),
                new("Klasse C (LKW >7,5t)", "KLASSE_C"),
                new("Klasse CE (Zugmaschine + Anhänger)", "KLASSE_CE"),
                new("Klasse D1 (Kleinbus)", "KLASSE_D1"),
                new("Klasse D (Bus)", "KLASSE_D"),
                new("Klasse DE (Bus mit Anhänger)", "KLASSE_DE"),
                new("Klasse T (Land-/Forstwirtschaft)", "KLASSE_T"),
                new("Klasse L (Land-/Forstwirtschaftliche Zugmaschinen)", "KLASSE_L"),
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
                new("Hauptuntersuchung (HU)", "HU_INSPECTION", "TÜV / DEKRA / GTÜ / KÜS", "HU Inspection", 24, true),
                new("Abgasuntersuchung (AU)", "AU_EMISSIONS", "TÜV / DEKRA / GTÜ / KÜS", "AU Emissions Test", 24, true),
                new("SP (Sicherheitsprüfung)", "SP_SAFETY", "TÜV / DEKRA", "SP Safety Check", 12, false),
                new("GSP (Gefahrgut-Sicherheitsprüfung)", "GSP_DANGEROUS_GOODS", "TÜV / DEKRA", "GSP Dangerous Goods", 12, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("Allianz", "ALLIANZ_DE"),
                new("AXA", "AXA_DE"),
                new("HUK-COBURG", "HUK_COBURG"),
                new("DEVK", "DEVK"),
                new("R+V Versicherung", "R_PLUS_V"),
                new("Generali", "GENERALI_DE"),
                new("Ergo", "ERGO"),
                new("Gothaer", "GOTHAER"),
                new("VHV", "VHV"),
                new("Württembergische", "WURTTEMBERGISCHE"),
                new("Signal Iduna", "SIGNAL_IDUNA"),
                new("Concordia", "CONCORDIA"),
                new("Itzehoer", "ITZEHOER"),
                new("Öffentliche Versicherungen", "OFFENTLICHE"),
                new("Provinzial", "PROVINZIAL"),
            }),
        new(
            "FR",
            "France",
            LicenseTypes: new LicenseTypeCatalogItem[]
            {
                new("Permis AM (Cyclomoteur)", "PERMIS_AM"),
                new("Permis A1 (Moto légère)", "PERMIS_A1"),
                new("Permis A2 (Moto puissance moyenne)", "PERMIS_A2"),
                new("Permis A (Moto)", "PERMIS_A"),
                new("Permis B (Voiture)", "PERMIS_B"),
                new("Permis BE (Voiture + Remorque)", "PERMIS_BE"),
                new("Permis C1 (Poids lourd 3,5-7,5t)", "PERMIS_C1"),
                new("Permis C (Poids lourd >7,5t)", "PERMIS_C"),
                new("Permis CE (Poids lourd + Remorque)", "PERMIS_CE"),
                new("Permis D1 (Minibus)", "PERMIS_D1"),
                new("Permis D (Autobus)", "PERMIS_D"),
                new("Permis DE (Autobus + Remorque)", "PERMIS_DE"),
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
                new("Contrôle Technique", "CONTROLE_TECHNIQUE", "DEKRA / SGS / AutoSécurité / AutoControl", "Contrôle Technique Inspection", 24, true),
                new("Contrôle Pollution", "CONTROLE_POLLUTION", "Centres agréés", "Pollution Check", 24, true),
                new("Contrôle Poids Lourds", "CONTROLE_PL", "DREAL", "PL Inspection", 12, false),
                new("Contrôle Transport Matières Dangereuses", "CONTROLE_TMD", "DREAL", "TMD Inspection", 12, false),
            },
            Insurers: new InsuranceCompanyCatalogItem[]
            {
                new("AXA", "AXA_FR"),
                new("MAIF", "MAIF"),
                new("MACIF", "MACIF"),
                new("Groupama", "GROUPE_ORAMA"),
                new("Allianz", "ALLIANZ_FR"),
                new("Generali", "GENERALI_FR"),
                new("MMA", "MMA"),
                new("Matmut", "MATMUT"),
                new("GMF", "GMF"),
                new("AG2R La Mondiale", "AG2R_LA_MONDIALE"),
                new("Covéa", "COVEA"),
                new("Pacifica", "PACIFICA"),
                new("Direct Assurance", "DIRECT_ASSURANCE"),
                new("Eurofil", "EUROFIL"),
                new("Leocare", "LEOCARE"),
            }),
    ];

    internal static CountryCatalogItem GetByCode(string code)
    {
        return Countries.FirstOrDefault(c => c.CountryCode == code)!;
    }
}
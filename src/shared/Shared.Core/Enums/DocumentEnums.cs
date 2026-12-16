namespace Shared.Core;

/// <summary>Generic document category for KYC. Not country-specific —
/// countries map their documents (Aadhaar, SSN, NRIC...) into these categories.</summary>
public enum DocumentCategory
{
    IdentityProof = 1,       // Passport, national ID, Aadhaar, SSN card
    AddressProof = 2,        // Utility bill, bank statement, rental agreement
    DrivingLicense = 3,      // Any country's driving licence
    IncomeProof = 4,         // Payslip, ITR, bank statement
    EmploymentProof = 5,     // Offer letter, employment ID
    VehicleRelated = 6,      // RC, insurance, permit for the vehicle
    Photograph = 7,          // Photo/signature uploads
    Other = 8
}

/// <summary>How a document type is verified.</summary>
public enum VerificationMethod
{
    None = 1,          // Upload only, manual review
    Otp = 2,           // OTP sent to registered mobile/email (e.g., Aadhaar OTP)
    ApiLookup = 3,     // Third-party API verification (e.g., PAN/DL registry)
    ManualReview = 4,  // Staff reviews uploaded photos/documents
    Biometric = 5      // Biometric/fingerprint match
}

/// <summary>Document verification status.</summary>
public enum VerificationDocumentStatus
{
    Pending = 1,
    Verified = 2,
    Rejected = 3,
    Expired = 4
}

public enum DocumentStatus
{
    Uploaded = 1,
    Queued = 2,
    Processing = 3,
    Processed = 4,
    Completed = 5,
    Failed = 6
}
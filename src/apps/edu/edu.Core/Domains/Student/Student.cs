using System;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Shared.Core;
namespace Edu.CoreEntities
{
    public class Student : OrgEntityAudit
    {
        public Guid Id { get; set; }
        [StringLength(200)]
        public string? ExternalSubject { get; set; }
        [StringLength(200)]
        public string? ExternalAccountRef { get; set; }
        public string? Title { get; set; }
        public required string FName { get; set; }
        public required string LName { get; set; }
        public DateOnly? DOB { get; set; }
        public int? NationalityId { get; set; }
        public string RegistrationNo { get; set; } = null!;
        public DateOnly? RegistrationDate { get; set; }
        public int? CasteId { get; set; }
        public int? ReservationCategoryId { get; set; }
        public string Address { get; set; } = null!;
        public int? PincodeId { get; set; }
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        [StringLength(200)] public string? GuardianExternalAccountRef { get; set; }
        public virtual ICollection<StudentBatch> StudentBatch { get; set; } = [];
        public string birthday
        {
            get
            {
                if (DOB is not null)
                {
                    return String.Format("{0}, {1}", DOB.Value.ToString("dd", CultureInfo.InvariantCulture), DOB.Value.ToString("MMMM", CultureInfo.InvariantCulture));
                }
                return string.Empty;
            }
        }
        public string Name { get { return String.Format("{0} {1}", FName, LName); } }
        public bool? IsDemo { get; set; }
    }
}

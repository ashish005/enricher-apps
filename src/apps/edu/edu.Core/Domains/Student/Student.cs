using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Shared.Core.Domains;
using IMS.Services;
namespace IMS.CoreEntities
{
    public class Student : OrgEntityAudit
    {
        public Student()
        {
            this.Profile = new ProfileDocument();
        }
        public Guid Id { get; set; }
        [StringLength(200)]
        public string? ExternalSubject { get; set; }
        [StringLength(200)]
        public string? ExternalAccountRef { get; set; }
        public string? Title { get; set; }
        public required string FName { get; set; }
        public required string LName { get; set; }
        public DateTime DOB { get; set; }
        public int? GenderId { get; set; }
        public int? MaritalStatusId { get; set; }
        public int? BloodGroupId { get; set; }
        public int? NationalityId { get; set; }
        public string RegistrationNo { get; set; } = null!;
        public DateTime RegistrationDate { get; set; }
        public int? CasteId { get; set; }
        public int? ReservationCategoryId { get; set; }
        public string Address { get; set; } = null!;
        public int? PincodeId { get; set; }
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        [StringLength(200)]
        public string? GuardianExternalAccountRef { get; set; }
        public Guid ProfileId { get; set; }
        public virtual ProfileDocument Profile { get; set; } = null!;
        public virtual UserGenderType Gender { get; set; } = null!;
        public virtual UserMaritalStatusType MaritalStatus { get; set; } = null!;
        public virtual BloodGroup BloodGroup { get; set; } = null!;

        public virtual UserReservationCategoryType ReservationCategory { get; set; } = null!;
        public virtual ICollection<StudentBatch> StudentBatch { get; set; } = [];
        public string birthday
        {
            get
            {
                if (!DOB.Equals(null))
                {
                    return String.Format("{0}, {1}", DOB.ToString("DD"), DOB.ToString("MMMM"));
                }
                return string.Empty;
            }
        }
        public string ProfileUrl { get { return Profile?.FileUrl ?? string.Empty; } }
        public string Name { get { return String.Format("{0} {1}", FName, LName); } }
        public bool? IsDemo { get; set; }
    }
}

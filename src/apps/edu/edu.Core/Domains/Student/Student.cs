using System;
using System.Linq;
using System.Collections.Generic;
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
        [ForeignKey("User")]
        public Guid UserId { get; set; }
        public string? Title { get; set; }
        public required string FName { get; set; }
        public required string LName { get; set; }
        public DateTime DOB { get; set; }
        public int? GenderId { get; set; }
        public int? MaritalStatusId { get; set; }
        public int? BloodGroupId { get; set; }
        public int? NationalityId { get; set; }
        public string RegistrationNo { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int? CasteId { get; set; }
        public int? ReservationCategoryId { get; set; }
        public string Address { get; set; }
        public int? PincodeId { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public Guid GuardianAccountId { get; set; }
        public Guid ProfileId { get; set; }
        public virtual ProfileDocument Profile { get; set; }
        public virtual User User { get; set; }
        public virtual UserGenderType Gender { get; set; }
        public virtual UserMaritalStatusType MaritalStatus { get; set; }
        public virtual BloodGroup BloodGroup { get; set; }
        public virtual Account GuardianAccount { get; set; }

        public virtual UserReservationCategoryType ReservationCategory { get; set; }
        public virtual ICollection<StudentBatch> StudentBatch { get; set; } = [];

        public virtual User CreatedByUser { get; set; }
        public virtual User ModifiedByUser { get; set; }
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
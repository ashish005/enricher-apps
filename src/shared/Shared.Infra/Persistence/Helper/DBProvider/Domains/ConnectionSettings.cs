using System.ComponentModel.DataAnnotations;

namespace DBProvider
{
    public class ConnectionSettings : IValidatable
    {
        public DatabaseType DatabaseType { get; set; }
        [Required]
        public required string DefaultConnection { get; set; }

        public void Validate() => Validator.ValidateObject(this, new ValidationContext(this), true);
    }
}

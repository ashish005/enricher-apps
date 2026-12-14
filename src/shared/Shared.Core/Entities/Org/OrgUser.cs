using System.ComponentModel.DataAnnotations;

namespace Shared.Core.Entities;

public class OrgUser
{
    public Guid Id { get; set; }
    public Guid ExternalUserRef { get; set; }

    [StringLength(200)]
    public string? Name { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? MobileNo { get; set; }
}
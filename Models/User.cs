using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class User
{
    public int Id { get; set; }

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string Role { get; set; } = null!;

    public string? Department { get; set; }
[JsonIgnore]
    public virtual ICollection<Auditlog> Auditlogs { get; set; } = new List<Auditlog>();
[JsonIgnore]
    public virtual ICollection<Labtest> Labtests { get; set; } = new List<Labtest>();
}

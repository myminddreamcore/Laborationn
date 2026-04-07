using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Auditlog
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Action { get; set; } = null!;

    public string? EntityType { get; set; }

    public int? EntityId { get; set; }

    public DateTime? EventTime { get; set; }

    [JsonIgnore]
    public virtual User User { get; set; } = null!;
}

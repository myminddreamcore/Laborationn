using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Materiallot
{
    public int Id { get; set; }

    public int MaterialId { get; set; }

    public string LotNumber { get; set; } = null!;

    public decimal? Quantity { get; set; }

    public string? Status { get; set; }
[JsonIgnore]
    public virtual ICollection<Labtest> Labtests { get; set; } = new List<Labtest>();
[JsonIgnore]
    public virtual Material Material { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Productionorder
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public DateTime? PlannedDate { get; set; }

    public string? Status { get; set; }
[JsonIgnore]
    public virtual Product Product { get; set; } = null!;
[JsonIgnore]
    public virtual ICollection<Productionbatch> Productionbatches { get; set; } = new List<Productionbatch>();
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Productionbatch
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int RecipeId { get; set; }

    public int TechcardId { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? Status { get; set; }
[JsonIgnore]
    public virtual ICollection<Batchsteplog> Batchsteplogs { get; set; } = new List<Batchsteplog>();
[JsonIgnore]
    public virtual Productionorder Order { get; set; } = null!;
[JsonIgnore]
    public virtual Recipe Recipe { get; set; } = null!;
[JsonIgnore]
    public virtual Techcard Techcard { get; set; } = null!;
}

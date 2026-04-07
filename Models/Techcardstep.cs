using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Techcardstep
{
    public int Id { get; set; }

    public int TechcardId { get; set; }

    public int StepOrder { get; set; }

    public string Name { get; set; } = null!;

    public string? Instruction { get; set; }

    public string? ParameterName { get; set; }

    public string? ParameterUnit { get; set; }

    public decimal? MinValue { get; set; }

    public decimal? MaxValue { get; set; }
[JsonIgnore]
    public virtual ICollection<Batchsteplog> Batchsteplogs { get; set; } = new List<Batchsteplog>();
[JsonIgnore]
    public virtual Techcard Techcard { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Batchsteplog
{
    public int Id { get; set; }

    public int BatchId { get; set; }

    public int StepId { get; set; }

    public decimal? ActualValue { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? DeviationComment { get; set; }
[JsonIgnore]
    public virtual Productionbatch Batch { get; set; } = null!;
[JsonIgnore]
    public virtual Techcardstep Step { get; set; } = null!;
}

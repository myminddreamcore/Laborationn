using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Labresult
{
    public int Id { get; set; }

    public int TestId { get; set; }

    public string ParameterName { get; set; } = null!;

    public decimal? ActualValue { get; set; }

    public int? IsPassed { get; set; }
[JsonIgnore]
    public virtual Labtest Test { get; set; } = null!;
}

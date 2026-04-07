using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Labtest
{
    public int Id { get; set; }

    public int LotId { get; set; }

    public DateTime? TestDate { get; set; }

    public int OperatorId { get; set; }

    public string? Status { get; set; }
[JsonIgnore]
    public virtual ICollection<Labresult> Labresults { get; set; } = new List<Labresult>();
[JsonIgnore]
    public virtual Materiallot Lot { get; set; } = null!;
[JsonIgnore]
    public virtual User Operator { get; set; } = null!;
}

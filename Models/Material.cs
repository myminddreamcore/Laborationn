using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Material
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Supplier { get; set; }
[JsonIgnore]
    public virtual ICollection<Materiallot> Materiallots { get; set; } = new List<Materiallot>();
[JsonIgnore]
    public virtual ICollection<Recipecomponent> Recipecomponents { get; set; } = new List<Recipecomponent>();
}

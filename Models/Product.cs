using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Type { get; set; }

    public string? Form { get; set; }

    public string? Status { get; set; }
[JsonIgnore]
    public virtual ICollection<Productionorder> Productionorders { get; set; } = new List<Productionorder>();
[JsonIgnore]
    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
[JsonIgnore]
    public virtual ICollection<Techcard> Techcards { get; set; } = new List<Techcard>();
}

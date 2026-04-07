using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
namespace Laborationn.Models;

public partial class Recipecomponent
{
    public int Id { get; set; }

    public int RecipeId { get; set; }

    public int MaterialId { get; set; }

    public decimal Percentage { get; set; }

    public int? LoadOrder { get; set; }
[JsonIgnore]
    public virtual Material Material { get; set; } = null!;
[JsonIgnore]
    public virtual Recipe Recipe { get; set; } = null!;
}

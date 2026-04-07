using Microsoft.AspNetCore.Mvc;
using Laborationn.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Laborationn.Models;
using Laborationn.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
namespace Laborationn.Controllers;

[ApiController]
[Route("[controller]")]
public class RecipeController : ControllerBase
{
   

    [HttpGet("GetAllRecipes")]
    public ActionResult Get()
    {
        using(var context = new LaborationContext()){
            List<Recipe> recipes = context.Recipes.ToList();
            if(recipes==null){
                return NotFound("не найдены рецептуры");
            }
            return Ok(recipes);
        }
    }
    [HttpGet("GetActiveRecipes")]
    public ActionResult GetActiveRecipes()
    {
        using(var context = new LaborationContext())
        {
            List<Recipe> recipes = context.Recipes.Where(x=>x.Status == "Active").ToList();
            
            return Ok(recipes.Count);
        }
    }
    [HttpGet("GetRecipe/{id}")]
    public ActionResult GetResipe(int id)
    {
        using(var context = new LaborationContext()){
            Recipe recipes = context.Recipes.FirstOrDefault(x=>x.Id==id);
            if(recipes==null){
                return NotFound("не найдена рецептура");
            }
            return Ok(recipes);
        }
    }
    [HttpPost("AddRecipe")]
    public ActionResult AddResipe(Recipe resipe)
    {
        using(var context = new LaborationContext()){
            Recipe recipes = context.Recipes.FirstOrDefault(x=>x.ProductId==resipe.ProductId && x.Version == resipe.Version && x.Status==resipe.Status);
            if(recipes!=null){
                return BadRequest("такая рецептура уже есть");
            }
            int max = context.Recipes.Any() ? context.Recipes.Max(x=>x.Id)+1 : 1;
            resipe.Id = max;
            context.Recipes.Add(resipe);
            context.SaveChanges();
            return Ok(recipes);
        }
    }
    [HttpPost("AddRecipeComponent")]
    public ActionResult AddRecipeComponent(Recipecomponent resipe)
    {
        using(var context = new LaborationContext()){
            Recipecomponent recipes = context.Recipecomponents.FirstOrDefault(x=>x.RecipeId==resipe.RecipeId && x.MaterialId == resipe.MaterialId && x.Percentage==resipe.Percentage && x.LoadOrder==resipe.LoadOrder);
            if(recipes!=null){
                return BadRequest("такой компонент уже есть");
            }
            int max = context.Recipecomponents.Any() ? context.Recipecomponents.Max(x=>x.Id)+1 : 1;
            resipe.Id = max;
            context.Recipecomponents.Add(resipe);
            context.SaveChanges();
            return Ok(recipes);
        }
    }
    [HttpPut("EditRecipeComponent")]
    public ActionResult EditRecipeComponent(Recipecomponent resipe)
    {
        using(var context = new LaborationContext()){
            Recipecomponent current = context.Recipecomponents.FirstOrDefault(x=>x.Id==resipe.Id );
            if(current==null){
                 return NotFound("компонент рецептуры не найден не найдена");
            }
 Recipecomponent recipes = context.Recipecomponents.FirstOrDefault(x=>x.RecipeId==resipe.RecipeId && x.MaterialId == resipe.MaterialId && x.Percentage==resipe.Percentage && x.LoadOrder==resipe.LoadOrder);            if(recipes!=null){
                return BadRequest("такой компонент рецептуры уже есть");
            }
            current.RecipeId = resipe.RecipeId;
            current.MaterialId = resipe.MaterialId;
            current.Percentage = resipe.Percentage;
             current.LoadOrder = resipe.LoadOrder;
            context.SaveChanges();
            return Ok(recipes);
        }
    }
    [HttpPut("EditRecipe")]
    public ActionResult EditResipe(Recipe resipe)
    {
        using(var context = new LaborationContext()){
            Recipe current = context.Recipes.FirstOrDefault(x=>x.Id==resipe.Id );
            if(current==null){
                 return NotFound("рецептура не найдена");
            }
            Recipe recipes = context.Recipes.FirstOrDefault(x=>x.ProductId==resipe.ProductId && x.Version == resipe.Version && x.Status==resipe.Status && x.Id!=current.Id);
            if(recipes!=null){
                return BadRequest("такая рецептура уже есть");
            }
            current.ProductId = resipe.ProductId;
            current.Version = resipe.Version;
            current.Status = resipe.Status;
            context.SaveChanges();
            return Ok(recipes);
        }
    }
    [HttpPut("EditStatus")]
    public ActionResult EditStatus(Recipe resipe)
    {
        using(var context = new LaborationContext())
        {
            Recipe current = context.Recipes.FirstOrDefault(x=>x.Id==resipe.Id );
            if(current==null){
                 return NotFound("рецептура не найдена");
            }
            Recipe recipes = context.Recipes.FirstOrDefault(x=>x.ProductId==resipe.ProductId && x.Version == resipe.Version && x.Status==resipe.Status && x.Id!=current.Id);
            if(recipes!=null){
                return BadRequest("такая рецептура уже есть");
            }
            current.Status = resipe.Status;
            context.SaveChanges();
            return Ok(recipes);
        }
    }
    [HttpPut("EditVersion")]
    public ActionResult EditVersion(Recipe resipe)
    {
        using(var context = new LaborationContext())
        {
            Recipe current = context.Recipes.FirstOrDefault(x=>x.Id==resipe.Id );
            if(current==null){
                 return NotFound("рецептура не найдена");
            }
            Recipe recipes = context.Recipes.FirstOrDefault(x=>x.ProductId==resipe.ProductId && x.Version == resipe.Version && x.Status==resipe.Status && x.Id!=current.Id);
            if(recipes!=null){
                return BadRequest("такая рецептура уже есть");
            }
            current.Version = resipe.Version;
            context.SaveChanges();
            return Ok(recipes);
        }
    }
}

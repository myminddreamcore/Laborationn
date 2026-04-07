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
public class ProductsController : ControllerBase
{
   

    [HttpGet("ActiveProducts")]
    public ActionResult ActiveProducts()
    {
        using(var context = new LaborationContext()){
            List<Product> recipes = context.Products.Where(x=>x.Status=="Active").ToList();
           
            return Ok(recipes.Count);
        }
    }
 
   
}

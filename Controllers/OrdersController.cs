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
public class OrdersController : ControllerBase
{
   

    [HttpGet("GetActiveOrders")]
    public ActionResult GetActiveOrders()
    {
        using(var context = new LaborationContext()){
            List<Productionorder> recipes = context.Productionorders.Where(x=>x.Status=="InProgress").ToList();
           
            return Ok(recipes.Count);
        }
    }
    
   
}

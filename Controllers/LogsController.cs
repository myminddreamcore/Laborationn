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
public class LogsController : ControllerBase
{
   

    [HttpGet("GetLogs")]
    public ActionResult GetLogs()
    {
        using(var context = new LaborationContext()){
            List<Auditlog> recipes = context.Auditlogs.ToList();
            return recipes.Count > 0 ? Ok(recipes) : NotFound();
        }
    }
    
   
}

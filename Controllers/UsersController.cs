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
public class UserController : ControllerBase
{
   

    [HttpPost("Auth/{login}/{password}")]
    public ActionResult Get(string login, string password)
    {
        using(var context = new LaborationContext()){
            Models.User user = context.Users.FirstOrDefault(x=>x.Login==login&& x.PasswordHash==password);
            if(user==null){
                return NotFound();
            }
            var claims = new [] {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };
            var jwt = new JwtSecurityToken(
                issuer: Source.issuer,
                audience: Source.audience,
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: new SigningCredentials(Source.GetSymmetricSecurityKey(), SecurityAlgorithms.HmacSha256));
            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            UserDTO userdto = new UserDTO(){ user=user, token = token};
            return Ok(userdto);
        }
    }
}

using Microsoft.IdentityModel.Tokens;
namespace Laborationn.Jwt;
public class Source
{
    public static string issuer = "serv";
    public static string audience = "serv";
    public static string key = "sekretkeysekretkeysekretkeysekretkey";
    public static SymmetricSecurityKey GetSymmetricSecurityKey() 
    => new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(key));
}
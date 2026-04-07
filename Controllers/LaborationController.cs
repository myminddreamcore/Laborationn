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
public class LaborationController : ControllerBase
{
   

    [HttpGet("GetAllWaiting")]
    public ActionResult GetAllWaiting()
    {
        using(var context = new LaborationContext()){
            List<Labtest> recipes = context.Labtests.Where(x=>x.Status=="InProgress").ToList();
            if(recipes==null){
                return NotFound("не найдены партии сырья");
            }
            return Ok(recipes);
        }
    }
    [HttpGet("GetAllControl")]
    public ActionResult GetAllControl()
    {
        using(var context = new LaborationContext()){
            List<Labtest> recipes = context.Labtests.Where(x=>x.Status=="OnControl").ToList();
            if(recipes==null){
                return NotFound("не найдены партии сырья");
            }
            return Ok(recipes);
        }
    }
    [HttpPut("AddLabtest")]
    public ActionResult AddLabtest(Labtest lab)
    {
        using(var context = new LaborationContext()){
            Labtest test = context.Labtests.FirstOrDefault(x=>x.Status==lab.Status&& x.LotId==lab.LotId && x.TestDate ==lab.TestDate && x.OperatorId == lab.OperatorId );
            if(test!=null){
                return NotFound("уже есть такой анализ");
            }
            lab.Id = context.Labtests.Any() ? context.Labtests.Max(x=>x.Id)+1:1;
            context.Labtests.Add(lab);
            context.SaveChanges();
            return Ok(lab);
        }
    }
    [HttpPut("AddLabresult")]
    public ActionResult AddLabresult(Labresult lab)
    {
        using(var context = new LaborationContext()){
            Labresult test = context.Labresults.FirstOrDefault(x=>x.TestId==lab.TestId&& x.ParameterName==lab.ParameterName && x.ActualValue ==lab.ActualValue && x.IsPassed == lab.IsPassed );
            if(test!=null){
                return NotFound("уже есть такой результат анализа");
            }
            lab.Id = context.Labresults.Any() ? context.Labresults.Max(x=>x.Id)+1:1;
            context.Labresults.Add(lab);
            context.SaveChanges();
            return Ok(lab);
        }
    }
    [HttpPut("StatusLabTest/{id}")]
    public ActionResult StatusLabTest(int id)
    {
        using(var context = new LaborationContext()){
            Labtest test = context.Labtests.FirstOrDefault(x=>x.Id==id);
            if(test!=null){
                return NotFound("нет такого теста");
            }
            test.Status="Ended";
            context.SaveChanges();
            return Ok(test);
        }
    }
    [HttpPut("ProductionBatchesBlocked/{id}")]
    public ActionResult ProductionBatchesBlocked(int id)
    {
        using(var context = new LaborationContext()){
            Productionbatch test = context.Productionbatches.FirstOrDefault(x=>x.Id==id);
            if(test!=null){
                return NotFound("нет такой партии");
            }
            test.Status="Blocked";
            context.SaveChanges();
            return Ok(test);
        }
    }
    [HttpPut("ProductionBatchesPass/{id}")]
    public ActionResult ProductionBatchesPass(int id)
    {
        using(var context = new LaborationContext()){
            Productionbatch test = context.Productionbatches.FirstOrDefault(x=>x.Id==id);
            if(test!=null){
                return NotFound("нет такой партии");
            }
            test.Status="Pass";
            context.SaveChanges();
            return Ok(test);
        }
    }

   
}

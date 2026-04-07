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
public class TechCardsController : ControllerBase
{
   

    [HttpGet("GetAllTechCards")]
    public ActionResult Get()
    {
        using(var context = new LaborationContext()){
            List<Techcard> recipes = context.Techcards.ToList();
            if(recipes==null){
                return NotFound("не найдены тех карты");
            }
            return Ok(recipes);
        }
    }
    [HttpGet("GetActiveBatches")]

    public ActionResult GetActiveBatches()
    {
        using(var context = new LaborationContext()){
            List<Productionbatch> recipes = context.Productionbatches.Where(x=>x.Status=="Active").ToList();
            
            return Ok(recipes.Count);
        }
    }
    [HttpGet("GetBlockedBatches")]

    public ActionResult GetBlockedBatches()
    {
        using(var context = new LaborationContext()){
            List<Productionbatch> recipes = context.Productionbatches.Where(x=>x.Status=="Blocked").ToList();
            
            return Ok(recipes.Count);
        }
    }
    [HttpGet("GetprogressBatches")]

    public ActionResult GetprogressBatches()
    {
        using(var context = new LaborationContext()){
            List<Productionbatch> recipes = context.Productionbatches.Where(x=>x.Status=="InProgress").ToList();
            
            return Ok(recipes.Count);
        }
    }
    [HttpGet("GetActiveTechCards")]
    public ActionResult GetActiveTechCards()
    {
        using(var context = new LaborationContext()){
            List<Techcard> recipes = context.Techcards.Where(x=>x.Status=="Active").ToList();
           
            return Ok(recipes.Count);
        }
    }
    [HttpGet("GetTechcard/{id}")]
    public ActionResult GetTechcard(int id)
    {
        using(var context = new LaborationContext()){
            Techcard recipes = context.Techcards.FirstOrDefault(x=>x.Id==id);
            if(recipes==null){
                return NotFound("не найдена тех карта");
            }
            return Ok(recipes);
        }
    }
    [HttpGet("GetAllProgramm/{id}")]
    public ActionResult GetAllProgramm(int id)
    {
        using(var context = new LaborationContext()){
            Productionbatch recipes = context.Productionbatches.FirstOrDefault(x=>x.Id==id);
            List<Techcardstep> steps = context.Techcardsteps.Where(x=>x.TechcardId == recipes.TechcardId).ToList();
            if(steps==null){
                return NotFound("не найденыа программа для выбранной партии");
            }
            return Ok(recipes);
        }
    }
    [HttpPost("TechCardStepAdd")]
    public ActionResult TechCardStepAdd(Techcardstep step)
    {
        using(var context = new LaborationContext()){
            step.Id = context.Techcardsteps.Any() ? context.Techcardsteps.Max(x=>x.Id)+1 : 1;
            context.Techcardsteps.Add(step);
            context.SaveChanges();
            return Ok(step);
        }
    }
    [HttpPut("TechCardStepEdit")]
    public ActionResult TechCardStepEdit(Techcardstep step)
    {
        using(var context = new LaborationContext()){
                        Techcardstep recipes = context.Techcardsteps.FirstOrDefault(x=>x.Id==step.Id);
                        step.Id = recipes.Id;
                        context.Techcardsteps.Remove(recipes);
                        context.Techcardsteps.Add(step);
             context.SaveChanges();
            return Ok(step);
        }
    }
    [HttpPut("TechCardStepEditStep")]
    public ActionResult TechCardStepEditStep(Techcardstep step)
    {
        using(var context = new LaborationContext()){
                        Techcardstep recipes = context.Techcardsteps.FirstOrDefault(x=>x.Id==step.Id);
                        recipes.StepOrder = step.StepOrder;
             context.SaveChanges();
            return Ok(recipes);
        }
    }
     [HttpPut("TechCardStepEditSteps")]
    public ActionResult TechCardStepEditSteps(Techcardstep step)
    {
        using(var context = new LaborationContext()){
                        Techcardstep recipes = context.Techcardsteps.FirstOrDefault(x=>x.Id==step.Id);
                        recipes.MinValue = step.MinValue;
                        recipes.MaxValue = step.MaxValue;
             context.SaveChanges();
            return Ok(recipes);
        }
    }
   
    
}

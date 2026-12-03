using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Layer.Controllers.People
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        [HttpPost("AddNewPerson",Name = "Adding New Person")]
        public ActionResult<int> AddPerson(/*Your DTO*/object ObPerson) 
        {

            return BadRequest("Not Init");
        } 

        
    

    }


}

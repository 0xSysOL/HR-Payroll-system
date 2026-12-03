using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Layer.Controllers.Users
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {


        [HttpPost("AddNewUser", Name = "Adding New User")]
        public ActionResult<int> AddUser(/*Your DTO*/object ObUser)
        {

            return BadRequest("Not Init");
        }



    }

}

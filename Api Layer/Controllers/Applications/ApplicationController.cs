using Business___HR.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DTO_Application;
using Models.Filters;
namespace Api_Layer.Controllers.Applications
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {

        [HttpGet("GetApplicationsActivity",Name = "Applications Activity")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public ActionResult<MApplicationActivity> GetApplicationsActivity([FromQuery] MFilterApplicationActivity mFilterApplication)
        {

            try 
            {
                return Ok(clsApplication_BL.GetApplicationActivities(mFilterApplication));
            }
            catch(Exception e)
            {
                clsAPIUtilities.SendExceptionInfo(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }


    
    }

}

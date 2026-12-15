using Business___HR.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DTO_Termination;

namespace Api_Layer.Controllers.Terminations
{
    [Route("api/[controller]")]
    [ApiController]
    public class TerminationController : ControllerBase
    {



        [HttpGet("GetTerminationsHistory/{EmployeeID:int}", Name = "Get Terminations History")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public ActionResult<MTerminationHistory> GetTerminationsHistory(int EmployeeID)
        {
            try
            {

                if (!clsEmployee_BL.IsEmployeeExists(EmployeeID))
                    return StatusCode(StatusCodes.Status204NoContent);

                return Ok(clsTermination_BL.TerminationsHistory(EmployeeID));

            }
            catch (Exception e)
            {
                clsAPIUtilities.ConvertExceptionToCostum(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }


    }
}

using Business___HR.Entities;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DTO_Vacation;
using Models.Filters;

namespace Api_Layer.Controllers.Vacations
{
    [Route("api/[controller]")]
    [ApiController]
    public class VacationController : ControllerBase
    {



        [HttpGet("VacationOverview", Name = "Vacation Overview")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<MVacationOverview> GetVacationOverview()
        {
            try
            {
                return Ok(clsVacation_BL.GetVacationOverview());
            }
            catch (Exception e)
            {
                clsAPIUtilities.SendExceptionInfo(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }


        [HttpGet("GetEmployeeVacationRecords", Name = "Employee Vacation Records")]
        public ActionResult<MEmployeeVacationRecord> GetEmployeeVacationRecord([FromQuery] MPagination pagination)
        {

            try
            {

                return Ok(clsVacation_BL.GetEmployeeVacationRecord(pagination));
            }
            catch (Exception e)
            {
                clsAPIUtilities.SendExceptionInfo(e);
                return StatusCode(StatusCodes.Status500InternalServerError);

            }

        }



    }


}

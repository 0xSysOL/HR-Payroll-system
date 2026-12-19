using Business___HR.Entities;
using Microsoft.AspNetCore.Mvc;
using Models.Filters;
using static Models.DTOs.DTO_Attendance.MAttendanceHistory;

namespace Api_Layer.Controllers.Attendances
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {


        [HttpGet("GetCalculateAttendances", Name = "Calculate Attendances")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<MCalculateAttendances> GetCalculateAttendances([FromQuery] MFilterAttendanceHistory mFilter)
        {

            try
            {
               return Ok(clsAttendance_BL.GetCalculateAttendances(mFilter));
            }
            catch (Exception e)
            {
                clsAPIUtilities.SendExceptionInfo(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }


        }


        [HttpGet("GetAttendanceRecords", Name = "Attendance Records")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<MAttendanceRecord> AttendanceRecords
            ([FromQuery] MPagination pagination, [FromQuery] MFilterAttendanceHistory mFilter)
        {

            try
            {
                return Ok(clsAttendance_BL.AttendanceRecords(pagination, mFilter));
            }
            catch (Exception e)
            {
                clsAPIUtilities.SendExceptionInfo(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }



    }


}

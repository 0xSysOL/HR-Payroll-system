using Business___HR.Entities;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.DTO_Employees;
using Models.Filters;
using static Models.DTOs.DTO_Employees.MEmployeeTeamAndManagerRelationship;
namespace Api_Layer.Controllers.Employees
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        [HttpGet("GetEmployeeDirectory", Name = "Employee Directory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<MEmployeeDirectory> EmployeeDirectory([FromQuery] MEmployeeDirectoryFilter filter)
        {

            try
            {
                return Ok(clsEmployee_BL.EmployeeDirectory(filter));

            }
            catch (Exception e)
            {
                clsAPIUtilities.SendExceptionInfo(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }


        [HttpGet("GetEmployeeDetails/{EmployeeID:int}", Name = "Employment Details")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public ActionResult<MEmploymentDetails> EmploymentDetails(int EmployeeID)
        {

            try
            {
                if (!clsEmployee_BL.IsEmployeeExists(EmployeeID))
                    return StatusCode(StatusCodes.Status204NoContent);


                return Ok(clsEmployee_BL.EmploymentDetails(EmployeeID));
            }
            catch (Exception e)
            {
                clsAPIUtilities.ConvertExceptionToCostum(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }


        [HttpGet("GetTeamAndManager/{ManagerID:int}", Name = "Get Team_Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<MManager> GetTeamANDManger(int ManagerID)
        {
            try
            {
                if (!clsEmployee_BL.IsEmployeeExists(ManagerID))
                    return StatusCode(StatusCodes.Status204NoContent);

                if (!clsEmployee_BL.IsManagerHasSubordinates(ManagerID))
                    return StatusCode(StatusCodes.Status204NoContent);


                return Ok(clsEmployee_BL.GetTeamANDManger(ManagerID));

            }
            catch (Exception e)
            {
                clsAPIUtilities.ConvertExceptionToCostum(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }

        [HttpGet("GetTerminationsHistory/{EmployeeID:int}", Name = "Get Terminations History")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public ActionResult<TerminationHistory> GetTerminationsHistory(int EmployeeID)
        {
            try
            {

                if (!clsEmployee_BL.IsEmployeeExists(EmployeeID))
                    return StatusCode(StatusCodes.Status204NoContent);

                return Ok(clsEmployee_BL.TerminationsHistory(EmployeeID));

            }
            catch (Exception e)
            {
                clsAPIUtilities.ConvertExceptionToCostum(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

        }



    }


}

using Business___HR.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs;
using Models.Filters;
using static Models.DTOs.clsDTOs_2;
namespace Api_Layer.Controllers.Employees
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        [HttpGet("GetEmployeeDirectory",Name = "Employee Directory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public ActionResult<MEmployeeDirectory> EmployeeDirectory([FromQuery] MEmployeeDirectoryFilter filter)
        {

            return Ok(clsEmployee_BL.EmployeeDirectory(filter));
        }



    }


}

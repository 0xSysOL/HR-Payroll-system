using Business___HR.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs;
using Models.DTOs.DTO_Employees;
using Models.Filters;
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

            try
            {
                return Ok(clsEmployee_BL.EmployeeDirectory(filter));

            }catch(Exception e)
            {
                /* to func*/ 
                //_ = Task.Run(async () =>
                //{
                //    await clsClient_BL.Start(clsAPIUtilities.ConvertExceptionToCostum(e));
                //});

                return StatusCode(500);
            }

        }



    }


}

using Business___HR.Entities;
using Business_Payroll.Entities;
using Microsoft.AspNetCore.Mvc;
using static Models.DTOs.NotValDTO_Employee;

namespace Api_Layer.Controllers.MonthlyPayroll
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollInfoController : ControllerBase
    {


        [HttpGet("GetMonthlyPayroll{PageNumber}/{RowPerPage}", Name = "Get Monthly Payroll")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<List<MMonthly_Payroll_DTO2>>> GetMonthlyPayroll(int PageNumber = 1,int RowPerPage = 10)
        {

            try
            {
                return Ok(clsMonthlyPayroll_BL.GetMonthlyPayroll(PageNumber,RowPerPage));
            }
            catch (Exception e)
            {
                _ = Task.Run(async () =>
                {
                    await clsClient_BL.Start(clsAPIUtilities.ConvertExceptionToCostum(e));
                });

                return StatusCode(500);
            }

        }


        


    }


}

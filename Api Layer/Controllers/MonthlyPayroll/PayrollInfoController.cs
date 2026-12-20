using Business___HR.Entities;
using Business_Payroll.Entities;
using Microsoft.AspNetCore.Mvc;
using static Models.DTOs.NotValDTO_Employee;
using Models.DTOs.DTO_Payroll;
using Models.Filters;

namespace Api_Layer.Controllers.MonthlyPayroll
{
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollInfoController : ControllerBase
    {

        /// <summary>
        /// Not Implmented
        /// </summary>
        /// <param name="PageNumber"></param>
        /// <param name="RowPerPage"></param>
        /// <returns></returns>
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


                clsAPIUtilities.SendExceptionInfo(e);
                return StatusCode(500);
            }

        }

        [HttpGet("GetPayrollRecords", Name = "Get Payroll Records")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<MGetPayrollReport> GetPayrollRecords([FromQuery] MPagination pagination)
        {

            try
            {
                return Ok(clsMonthlyPayroll_BL.GetPayrollRecords(pagination));
            }catch(Exception e)
            {
                clsAPIUtilities.SendExceptionInfo(e);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }


        }
        


    }


}

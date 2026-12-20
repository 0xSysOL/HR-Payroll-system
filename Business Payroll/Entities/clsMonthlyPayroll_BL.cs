using Data_Layer.Entities;
using static Models.DTOs.NotValDTO_Employee;
using Models.DTOs.DTO_Payroll;
using Models.Filters;

namespace Business_Payroll.Entities
{
    public class clsMonthlyPayroll_BL
    {


        public static List<MMonthly_Payroll_DTO2> GetMonthlyPayroll(int PageNumber, int RowPerPage)
        {

            return clsMonthlyPayroll_DL.GetMonthlyPayroll(PageNumber, RowPerPage);

        }


        public static List<MGetPayrollReport> GetPayrollRecords(MPagination pagination)
        {
            return clsMonthlyPayroll_DL.GetPayrollRecords(pagination);
        }


    }



}

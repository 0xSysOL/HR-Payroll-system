using Data_Layer.Entities;
using static Models.DTOs.clsDTOs_2;

namespace Business_Payroll.Entities
{
    public class clsMonthlyPayroll_BL
    {


        public static List<MMonthly_Payroll_DTO2> GetMonthlyPayroll(int PageNumber, int RowPerPage)
        {

            return clsMonthlyPayroll_DL.GetMonthlyPayroll(PageNumber, RowPerPage);

        }





    }



}

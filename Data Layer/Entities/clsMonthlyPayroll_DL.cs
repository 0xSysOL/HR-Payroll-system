using Data_Layer.Configuration;
using Microsoft.Data.SqlClient;
using Models.DTOs.DTO_Payroll;
using Models.Filters;
using static Data_Layer.clsQueries;
using static Data_Layer.clsQueries.clsQMonthlyPayroll;
using static Data_Layer.Utilities_DB;
using static Models.DTOs.NotValDTO_Employee;
using static System.Data.CommandType;
namespace Data_Layer.Entities
{
    public class clsMonthlyPayroll_DL 
    {


        public static List<MMonthly_Payroll_DTO2> GetMonthlyPayroll(int PageNumber, int RowPerPage)
        {


            using (SqlConnection connection = clsSetting.GetSqlConnection())
            {
                SqlCommand command = GetSQL_Command(clsQMonthlyPayroll.GetMonthlyPayroll, connection, StoredProcedure);
                AddPaginationToSqlCommand(command, PageNumber, RowPerPage);

                connection.Open();
                    return ConvertRowsToClassesOB<MMonthly_Payroll_DTO2>(SelectRecords_Execute(command));

            }

        }

        public static List<MGetPayrollReport> GetPayrollRecords(MPagination pagination)
        {
            using(SqlConnection connection = clsSetting.GetSqlConnection())
            {
                SqlCommand command = GetSQL_Command(clsQMonthlyPayroll.GetPayrollRecords,connection,StoredProcedure);
                AddPaginationToSqlCommand(command, pagination.PageNumber, pagination.RowPerPage);
                connection.Open();
                return ConvertRowsToClassesOB<MGetPayrollReport>(SelectRecords_Execute(command));
            }

        }

    }


}

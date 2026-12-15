using Data_Layer.Configuration;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Data.SqlClient;
using Models.DTOs;
using Models.DTOs.DTO_Vacation;
using Models.Filters;
using System.Data;
using static Data_Layer.clsQueries;
using static Data_Layer.clsQueries.clsQVacation;
namespace Data_Layer.Entities
{
    public class clsVacation_DL
    {

        public static bool Add(MVacation StrVacation)
        {

            using(SqlConnection connection = clsSetting.GetSqlConnection())
            {
                SqlCommand command = Utilities_DB.GetSQL_Command(AddVacation, connection, CommandType.StoredProcedure);

                Utilities_DB.AddParametersWithValue<MVacation>(command, StrVacation);
                connection.Open();

                StrVacation.VacationID = Utilities_DB.Inserting_Execute(command);
               
                return StrVacation.VacationID == null || StrVacation.VacationID < 0 ? false : true;

            }



        }
        public static MVacationOverview? GetVacationOverview()
        {
            using(SqlConnection connection = clsSetting.GetSqlConnection())
            {
                SqlCommand command = Utilities_DB.GetSQL_Command(clsQVacation.GetVacationOverview, connection, CommandType.StoredProcedure);
                connection.Open();
                return Utilities_DB.ConvertRowToClassesOB<MVacationOverview>(Utilities_DB.SelectRecords_Execute(command));
            }

        }


        public static List<MEmployeeVacationRecord> GetEmployeeVacationRecord(MPagination pagination)
        {
            using(SqlConnection connection = clsSetting.GetSqlConnection())
            {
                SqlCommand command = Utilities_DB.GetSQL_Command(clsQVacation.GetEmployeeVacationRecord, connection, CommandType.StoredProcedure);
                Utilities_DB.AddPaginationToSqlCommand(command, pagination.PageNumber, pagination.RowPerPage);
                connection.Open();
                return Utilities_DB.ConvertRowsToClassesOB<MEmployeeVacationRecord>(Utilities_DB.SelectRecords_Execute(command));
            }


        }






    }


}

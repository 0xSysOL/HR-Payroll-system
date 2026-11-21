using Data_Layer.Configuration;
using Microsoft.Data.SqlClient;
using Models.Entities;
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

    }


}

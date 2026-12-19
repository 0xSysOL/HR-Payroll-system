using Data_Layer.Configuration;
using Microsoft.Data.SqlClient;
using Models.Filters;
using static Data_Layer.clsQueries;
using static Models.DTOs.DTO_Attendance.MAttendanceHistory;
using static System.Data.CommandType;
namespace Data_Layer.Entities
{
    public class clsAttendance_DL
    {

        public static MCalculateAttendances GetCalculateAttendances(MFilterAttendanceHistory mFilter)
        {

            using (SqlConnection connection = clsSetting.GetSqlConnection())
            {
                SqlCommand command = Utilities_DB.GetSQL_Command(clsQAttendance.GetCalculateAttendances, connection, StoredProcedure);
                Utilities_DB.AddParametersWithValue<MFilterAttendanceHistory>(command, mFilter);
                connection.Open();
                return Utilities_DB.ConvertRowToClassesOB<MCalculateAttendances>(Utilities_DB.SelectRecords_Execute(command));
            }
        }
        public static List<MAttendanceRecord> AttendanceRecords(MPagination pagination, MFilterAttendanceHistory mFilter)
        {

            using (SqlConnection connection = clsSetting.GetSqlConnection())
            {
                SqlCommand command = Utilities_DB.GetSQL_Command(clsQAttendance.GetAttendanceRecords, connection, StoredProcedure);
                Utilities_DB.AddPaginationToSqlCommand(command, pagination.PageNumber, pagination.RowPerPage);
                Utilities_DB.AddParametersWithValue<MFilterAttendanceHistory>(command, mFilter);
                connection.Open();
                return Utilities_DB.ConvertRowsToClassesOB<MAttendanceRecord>(Utilities_DB.SelectRecords_Execute(command));
            }

        }

    }



}

using Data_Layer.Entities;
using Models.Filters;
using static Models.DTOs.DTO_Attendance.MAttendanceHistory;

namespace Business___HR.Entities
{
    public class clsAttendance_BL
    {


        public static MCalculateAttendances GetCalculateAttendances(MFilterAttendanceHistory mFilter)
        {
            return clsAttendance_DL.GetCalculateAttendances(mFilter);
        }

        public static List<MAttendanceRecord> AttendanceRecords(MPagination pagination, MFilterAttendanceHistory mFilter)
        {
            return clsAttendance_DL.AttendanceRecords(pagination, mFilter);
        }


    }

}

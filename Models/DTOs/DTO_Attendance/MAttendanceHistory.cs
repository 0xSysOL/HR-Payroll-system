using System;
using System.Collections.Generic;
using System.Text;

namespace Models.DTOs.DTO_Attendance
{
    public class MAttendanceHistory
    {

        public class MCalculateAttendances
        {
            [DbColumn("AttendanceRecords")]
            public int AttendanceRecords { get; set; }

            [DbColumn("CheckOutRecorded")]
            public int CheckOutRecorded { get; set; }

            [DbColumn("CheckOutNotRecorded")]
            public int CheckOutNotRecorded { get; set; }

        }

        public class MAttendanceRecord
        {
            [DbColumn("AttendanceDate")]
            public DateTime AttendanceDate { get; set; }

            [DbColumn("CheckInTime")]
            public TimeOnly CheckInTime { get; set; }

            [DbColumn("CheckOutTime")]
            public TimeOnly? CheckOutTime { get; set; }

            [DbColumn("DatePeriod")]
            public TimeOnly DatePeriod { get; set; }

            [DbColumn("ScheduledShiftStart")]
            public TimeOnly ScheduledShiftStart { get; set; }

            [DbColumn("ScheduledShiftEnd")]
            public TimeOnly ScheduledShiftEnd { get; set; }


        }



    }

}

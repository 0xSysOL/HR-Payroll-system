using Models.Filters;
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

            [DbColumn("CheckOutsRecorded")]
            public int CheckOutRecorded { get; set; }

            [DbColumn("CheckOutsNotRecorded")]
            public int CheckOutsNotRecorded { get; set; }

        }

        public class MAttendanceRecord
        {
            [DbColumn("AttendanceDate")]
            public DateTime AttendanceDate { get; set; }

            [DbColumn("CheckInTime")]
            public TimeSpan CheckInTime { get; set; }

            [DbColumn("CheckOutTime")]
            public TimeSpan? CheckOutTime { get; set; }

            [DbColumn("DatePeriod")]
            public string DatePeriod { get; set; }

            [DbColumn("ScheduledShiftStart")]
            public TimeSpan ScheduledShiftStart { get; set; }

            [DbColumn("ScheduledShiftEnd")]
            public TimeSpan ScheduledShiftEnd { get; set; }

            [DbColumn("EmployeeID")]
            public int EmployeeID { get; set; }



        }



    }

}

using Models.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Filters
{
    public class MFilterAttendanceHistory
    {

        [DbColumn("ThisMonth")]
        public DateOnly? ThisMonth { get; set; }

        [DbColumn("FromDate")]
        public DateOnly? FromDate { get; set; }

        [DbColumn("ToDate")]
        public DateOnly? ToDate { get; set; }



    }


}

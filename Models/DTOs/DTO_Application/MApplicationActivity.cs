using System;
using System.Collections.Generic;
using System.Text;

namespace Models.DTOs.DTO_Application
{
    public class MApplicationActivity
    {


        [DbColumn("ApplicationNo")]
        public int ApplicationNo { get; set; }


        [DbColumn("SubmittedDate")]
        public DateTime SubmittedDate { get; set; }


        [DbColumn("LastStatusDate")]
        public DateTime LastStatusDate { get; set; }


        [DbColumn("Status")]
        public string Status { get; set; }


        [DbColumn("Name")]
        public string Name { get; set; }
    
    
    }


}

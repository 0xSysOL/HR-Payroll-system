using System;
using System.Collections.Generic;
using System.Text;

namespace Models.DTOs.DTO_Employee
{
    public class MEmploymentDetails
    {
        [DbColumn("EmployeeID")]
        public int ID { get; set; }

        [DbColumn("HireDate")]
        public DateTime HireDate { get; set; }


        [DbColumn("Department")]
        public string Department { get; set; }

        [DbColumn("JobTitle")]
        public string JobTitle { get; set; }

        [DbColumn("DirctManager")]
        public string? DirectManager { get; set; }

        [DbColumn("CreateByUser")]
        public string CreateByUser { get; set; }

        [DbColumn("Status")]
        public string Status { get; set; }



    }

}

using System;
using System.Collections.Generic;
using System.Text;

namespace Models.DTOs.DTO_Employee
{

    public class MEmployeeTeamAndManagerRelationship
    {

        public class MManager
        {
            [DbColumn("NumberOfDirectReports")]
            public int NumberOfDirectReports { get; set; }

            [DbColumn("Manager")]
            public string Manager { get; set; }

            public List<MTeamEmployees> Team { get; set; } = new();


        }

        public class MTeamEmployees
        {
            [DbColumn("EmployeeName")]
            public string EmployeeName { get; set; }

            [DbColumn("JobTitle")]
            public string JobTitle { get; set; }

            [DbColumn("Department")]
            public string Department { get; set; }

            [DbColumn("HireDate")]
            public DateTime HireDate { get; set; }

            [DbColumn("Status")]
            public string Status { get; set; }



        }


    }


}

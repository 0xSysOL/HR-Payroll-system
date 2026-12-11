namespace Models.DTOs.DTO_Employees
{

    /// <summary>
    /// Employees Directory
    /// </summary>
    public class MEmployeeDirectory
    {
        /// <summary>
        /// FullName
        /// </summary>
        [DTOs.DbColumnAttribute("FullName")]
        public string FullName { get; set; }

        [DTOs.DbColumnAttribute("NationalNo")]
        public string NationalNo { get; set; }

        [DTOs.DbColumnAttribute("Department")]
        public string Department { get; set; }


        [DTOs.DbColumnAttribute("JobTitle")]
        public string JobTitle { get; set; }

        [DTOs.DbColumnAttribute("HireDate")]
        public DateTime HireDate { get; set; }

        [DTOs.DbColumnAttribute("Status")]
        public string Status { get; set; }
        /// <summary>
        /// FullName Of Direct Manger
        /// </summary>
        /// 
        [DTOs.DbColumnAttribute("DirectManager")]
        public string DirectManager { get; set; }




    }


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



    public class MEmployeeTeamAndManagerRelationship
    {

        public class clsManager
        {
            public int NumberOfDirectReports { get; set; }
            public string Manager { get; set; }

            public List<clsEmployee> Team = new List<clsEmployee>();


        }

        public class clsEmployee
        {
            public string EmployeeName { get; set; }
            public string JobTitle { get; set; }
            public string Department { get; set; }
            public DateTime HireDate { get; set; }
            public string Status { get; set; }



        }


    }


}

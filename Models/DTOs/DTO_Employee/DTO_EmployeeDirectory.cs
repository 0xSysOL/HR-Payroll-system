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

        public class MManager
        {
            [DbColumn("NumberOfDirectReports")]
            public int NumberOfDirectReports { get; set; }

            [DbColumn("Manager")]
            public string Manager { get; set; }

            public List<MTeamEmployees> Team { get; set;} = new();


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



    public class TerminationHistory
    {
       public DateTime TerminationDate { get; set; }

        public string Reason { get; set; }

        public string? Description { get; set; }

        public string RecordedBy { get; set; }

    }



}

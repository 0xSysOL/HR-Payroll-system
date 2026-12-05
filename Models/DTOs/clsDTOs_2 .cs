namespace Models.DTOs
{


    public class NotValDTO_Employee
    {

        /// <summary>
        /// Dont Use It i Didn't Check
        /// </summary>
        public class MMonthly_Payroll_DTO2
        {
            [DbColumnAttribute("MPayrollID")]
            public int? MPayrollID { get; set; }

            [DbColumnAttribute("BaseSalary")]
            public decimal? BaseSalary { get; set; }

            [DbColumnAttribute("SalaryDeduction")]
            public decimal? SalaryDeduction { get; set; }

            [DbColumnAttribute("NetSalary")]
            public decimal? NetSalary { get; set; }

            [DbColumnAttribute("CreateDate")]
            public DateTime? CreateDate { get; set; }

            [DbColumnAttribute("PaidDate")]
            public DateTime? PaidDate { get; set; }

            [DbColumnAttribute("ReportID")]
            public int? ReportID { get; set; }

            [DbColumnAttribute("CompletedByUserID")]
            public int? CompletedByUserID { get; set; }

            [DbColumnAttribute("EmployeeID")]
            public int? EmployeeID { get; set; }

            [DbColumnAttribute("Status")]
            public string? Status { get; set; }



        }




        /// <summary>
        /// Employees Directory
        /// </summary>
        //public class MEmployeeDirectory
        //{
        //    /// <summary>
        //    /// FullName
        //    /// </summary>
        //    [DTOs.DbColumnAttribute("FullName")]
        //    public string FullName { get; set; }

        //    [DTOs.DbColumnAttribute("NationalNo")]
        //    public string NationalNo { get; set; }

        //    [DTOs.DbColumnAttribute("Department")]
        //    public string Department { get; set; }


        //    [DTOs.DbColumnAttribute("JobTitle")]
        //    public string JobTitle { get; set; }

        //    [DTOs.DbColumnAttribute("HireDate")]
        //    public DateTime HireDate { get; set; }

        //    [DTOs.DbColumnAttribute("Status")]
        //    public string Status { get; set; }
        //    /// <summary>
        //    /// FullName Of Direct Manger
        //    /// </summary>
        //    /// 
        //    [DTOs.DbColumnAttribute("DirectManager")]
        //    public string DirectManager { get; set; }




        //}






    }



}

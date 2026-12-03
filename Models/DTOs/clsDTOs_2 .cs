namespace Models.DTOs
{


    public class clsDTOs_2
    {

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
        public class MEmployeeDirectory
        {
            /// <summary>
            /// FullName
            /// </summary>
            [DTOs.DbColumnAttribute("FullName")]
            string FullName { get; set; }

            [DTOs.DbColumnAttribute("NationalNo")]
            string NationalNo { get; set; }

            [DTOs.DbColumnAttribute("Department")]
            string Department { get; set; }


            [DTOs.DbColumnAttribute("JobTitle")]
            string JobTitle { get; set; }

            [DTOs.DbColumnAttribute("HireDate")]
            DateTime HireDate { get; set; }

            [DTOs.DbColumnAttribute("Status")]
            byte Status { get; set; }
            /// <summary>
            /// FullName Of Direct Manger
            /// </summary>
            /// 
            [DTOs.DbColumnAttribute("DirectManager")]
            string DirectManager { get; set; }




        }




    }



}

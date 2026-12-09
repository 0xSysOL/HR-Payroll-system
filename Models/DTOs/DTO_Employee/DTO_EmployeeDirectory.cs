using System;
using System.Collections.Generic;
using System.Text;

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
     public   int ID { get; set; }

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

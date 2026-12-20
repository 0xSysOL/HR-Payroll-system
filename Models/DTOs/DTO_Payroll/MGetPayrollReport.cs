namespace Models.DTOs.DTO_Payroll
{


    /// <summary>
    /// Current Salary and Payroll History (Compensation & Payroll History)
    /// </summary>
    public class MGetPayrollReport
    {

        [DbColumn("ReportFinancialDate")]
        public DateTime ReportFinancialDate { get; set; }

        [DbColumn("BaseSalary")]
        public decimal BaseSalary { get; set; }

        [DbColumn("Deduction")]
        public decimal Deductions { get; set; }

        [DbColumn("NetSalary")]
        public decimal NetSalary { get; set; }

        [DbColumn("RecordCreationDate")]
        public DateTime RecordCreationDate { get; set; }

        [DbColumn("PaymentDate")]
        public DateTime? PaymentDate { get; set; }

        [DbColumn("Status")]
        public string Status { get; set; }

        [DbColumn("CompletedByUser")]
        public string CompletedByUser { get; set; }

        [DbColumn("EmployeeID")]
        public int EmployeeID { get; set; }


    }



}

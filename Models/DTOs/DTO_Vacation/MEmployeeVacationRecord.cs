namespace Models.DTOs.DTO_Vacation
{
    public class MEmployeeVacationRecord
    {

        [DbColumn("VacationType")]
        public string VacationType { get; set; }

        [DbColumn("StartDate")]
        public DateTime StartDate { get; set; }

        [DbColumn("EndDate")]
        public DateTime EndDate { get; set; }

        [DbColumn("ActualDays")]
        public byte ActualDays { get; set; }

        [DbColumn("VacationReason")]
        public string VacationReason { get; set; }

        [DbColumn("VacationStatus")]
        public string VacationStatus { get; set; }

        [DbColumn("RequestDate")]
        public DateTime RequestDate { get; set; }

        [DbColumn("ApplicationID")]
        public int ApplicationID { get; set; }


    }
}

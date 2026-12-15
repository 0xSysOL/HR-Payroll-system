namespace Models.DTOs.DTO_Vacation
{
    public class MVacationOverview
    {
        [DbColumn("VacationRequests")]
        public int VacationRequests { get; set; }

        [DbColumn("RecordedVacationDays")]
        public int RecordedVacationDays { get; set; }

        [DbColumn("RecordedSickLeaveDays")]
        public int RecordedSickLeaveDays { get; set; }


    }


}

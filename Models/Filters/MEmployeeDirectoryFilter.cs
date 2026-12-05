namespace Models.Filters
{
    public class MEmployeeDirectoryFilter
    {

        [DTOs.DbColumnAttribute("ColumnName")]
       public string? ColumnName { get; set; }

        [DTOs.DbColumn("Value")]
        public string? Value { get; set; }

        [DTOs.DbColumnAttribute("JobTitle")]
        public string? JobTitle { get; set; }

        [DTOs.DbColumnAttribute("Status")]
        public string? Status { get; set; }

    }


}

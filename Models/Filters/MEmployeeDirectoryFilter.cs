namespace Models.Filters
{
    public class MEmployeeDirectoryFilter
    {

        [DTOs.DbColumnAttribute("ColumnName")]
        string? ColumnName { get; set; }

        [DTOs.DbColumnAttribute("JobTitle")]
        string? JobTitle { get; set; }

        [DTOs.DbColumnAttribute("Status")]
        byte? Status { get; set; }

    }


}

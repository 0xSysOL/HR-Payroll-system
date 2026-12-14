using Models.DTOs;

namespace Models.Filters
{
    public class Pagination
    {


        [DbColumn("PageNumber")]
        public int PageNumber { get; set; }

        [DbColumn("RowPerPage")]
        public int RowPerPage { get; set; }



    }

}

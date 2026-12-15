using Models.DTOs;

namespace Models.Filters
{
    public class MFilterApplicationActivity : MPagination
    {
        [DbColumn("ApplicationType")]
        public byte? ApplicationType { get; set; }

        [DbColumn("Status")]
        public byte? Status { get; set; }

        [DbColumn("Period")]
        public DateTime? Period { get; set; }
        
        [DbColumn("IsUpwardTrend")]
        public bool? IsUpwardTrend { get; set; }


    }


}

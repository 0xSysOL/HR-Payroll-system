using System;
using System.Collections.Generic;
using System.Text;

namespace Models.DTOs.DTO_Termination
{
    public class MTerminationHistory
    {
        [DbColumn("TerminationDate")]
        public DateTime TerminationDate { get; set; }

        [DbColumn("Reason")]
        public string Reason { get; set; }


        [DbColumn("Description")]
        public string? Description { get; set; }


        [DbColumn("RecordedBy")]

        public string RecordedBy { get; set; }

    }


}

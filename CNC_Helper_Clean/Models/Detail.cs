using System.Collections.Generic;

namespace CNC_Helper_Clean.Models
{
    public class Detail
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public string Issues { get; set; }

        public string Solutions { get; set; }

        public List<MediaFile> MediaFiles { get; set; }
            = new List<MediaFile>();
    }
}
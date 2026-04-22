using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSession.Entities.Models
{
    public class MeetingRequest
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } // Pending / Approved / Rejected
        public DateTime RequestedAt { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSession.Entities.Models
{
    public class RoomAllocation
    {
        public int Id { get; set; }
        public int MeetingRequestId { get; set; }

        [ForeignKey("MeetingRequestId")]
        public MeetingRequest MeetingRequest { get; set; }
        public int MeetingRoomId { get; set; }

        [ForeignKey("MeetingRoomId")]
        public MeetingRoom MeetingRoom { get; set; }

        public DateTime AllocatedAt { get; set; }
    }
}

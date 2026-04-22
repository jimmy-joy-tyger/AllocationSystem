using CustomerSession.Entities;
using CustomerSession.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSession
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.PersonTypes.Any())
            {
                context.PersonTypes.AddRange(
                    new PersonType { TypeName = "Normal", Priority = 1 },
                    new PersonType { TypeName = "VIP", Priority = 10 }
                );
            }

            if (!context.MeetingRooms.Any())
            {
                context.MeetingRooms.AddRange(
                    new MeetingRoom { RoomName = "Room A", Capacity = 4, Priority = 3 },
                    new MeetingRoom { RoomName = "Room B", Capacity = 8, Priority = 6 },
                    new MeetingRoom { RoomName = "VIP Room", Capacity = 10, Priority = 10 }
                );
            }

            context.SaveChanges();
        }
    }
}

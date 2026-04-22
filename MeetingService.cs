using CustomerSession.Entities;
using CustomerSession.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerSession.Business
{
    public class MeetingService
    {
        private readonly AppDbContext _context;

        public MeetingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreatePersonAsync(string name, string personTypeName)
        {
            // Step 1: Get PersonType (Normal / VIP)
            var personType = await _context.PersonTypes
                .FirstOrDefaultAsync(x => x.TypeName == personTypeName);

            if (personType == null)
                throw new Exception($"PersonType '{personTypeName}' not found");

            // Step 2: Create Person
            var person = new Person
            {
                Name = name,
                PersonTypeId = personType.Id
            };

            _context.Persons.Add(person);
            await _context.SaveChangesAsync();

            return person.Id;
        }

        public async Task<int> CreateMeetingRequestAsync(int personId, DateTime start, DateTime end)
        {
            var request = new MeetingRequest
            {
                PersonId = personId,
                StartTime = start,
                EndTime = end,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            _context.MeetingRequests.Add(request);
            await _context.SaveChangesAsync();

            await AllocateRoomAsync(request.Id);

            return request.Id;
        }

        private async Task AllocateRoomAsync(int requestId)
        {
            var request = await _context.MeetingRequests
                .FirstOrDefaultAsync(x => x.Id == requestId);

            if (request == null) return;

            var person = await _context.Persons
                .Include(p => p.PersonType)
                .FirstOrDefaultAsync(p => p.Id == request.PersonId);

            if (person == null) return;

            // Step 1: Get all rooms ordered by priority
            var rooms = await _context.MeetingRooms
                .OrderByDescending(r => r.Priority)
                .ToListAsync();

            foreach (var room in rooms)
            {
                // Step 2: Check if room is free
                bool isBooked = await _context.RoomAllocations
                    .Include(a => a.MeetingRequest)
                    .AnyAsync(a =>
                        a.MeetingRoomId == room.Id &&
                        a.MeetingRequest.StartTime < request.EndTime &&
                        a.MeetingRequest.EndTime > request.StartTime
                    );

                if (isBooked) continue;

                // Step 3: Apply VIP logic
                if (person.PersonType.TypeName == "Normal" && room.Priority > 5)
                    continue; // restrict normal users

                // Step 4: Allocate
                var allocation = new RoomAllocation
                {
                    MeetingRequestId = request.Id,
                    MeetingRoomId = room.Id,
                    AllocatedAt = DateTime.UtcNow
                };

                _context.RoomAllocations.Add(allocation);

                request.Status = "Approved";

                await _context.SaveChangesAsync();
                return;
            }

            // Step 5: No room found
            request.Status = "Rejected";
            await _context.SaveChangesAsync();
        }
    }
}

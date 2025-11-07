using Microsoft.EntityFrameworkCore;
using TestBackend.Data;
using TestBackend.Data.Model;
using TestBackend.Dtos;
using TestBackend.Services.Abstraction;

namespace TestBackend.Services
{
    public class BookingService : IBookingService
    {
        private readonly BookingDbContext _dbContext;

        public BookingService(BookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseDto> Book(BookingRequestDto bookingRequest)
        {
            var reqDuration = TimeSpan.FromMinutes(bookingRequest.DurationMinutes);
            var reqEndTime = bookingRequest.StartTime.Add(reqDuration);

            var rooms = await _dbContext.Rooms.Include(x => x.Bookings).ToListAsync();

            var sRooms = rooms.Where(x => x.Capacity >= bookingRequest.People).ToList();

            var suggestions = new List<(string rName, DateTime sTime)>();

            foreach(var room in sRooms)
            {
                var conflict = room.Bookings.Any(e => (bookingRequest.StartTime < e.EndTime) && reqEndTime > e.StartTime);

                // If no conflict create new booking
                if (!conflict)
                {
                    var booking = new Booking
                    {
                        Name = bookingRequest.Name,
                        StartTime = bookingRequest.StartTime,
                        EndTime = reqEndTime,
                        RoomId = room.Id
                    };

                    _dbContext.Bookings.Add(booking);
                    await _dbContext.SaveChangesAsync();

                    return new ResponseDto
                    {
                        IsSuccess = true,
                        Message = $"Booking confirmed in room {room.Name}",
                        Suggestion = ""
                    };
                }

                var sortedConflicts = room.Bookings
                    .Where(x => x.EndTime > bookingRequest.StartTime)
                    .OrderBy(x => x.EndTime)
                    .ToList();

                foreach(var cb in sortedConflicts)
                {
                    var suggestedStartTime = cb.EndTime;
                    var suggestedEndTime = suggestedStartTime.Add(reqDuration);

                    var suggestedConflict = room.Bookings.Any(b => (suggestedStartTime < b.EndTime) && (suggestedEndTime > b.StartTime));
                    suggestions.Add((room.Name, suggestedStartTime));
                }
                
                if (suggestions.Count != 0)
                {
                    var s = suggestions.First();
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Message = $"Rejected, available on {s.rName}",
                        Suggestion = s.sTime.ToString("o")
                    };
                }
            }
            return new ResponseDto
            {
                IsSuccess = false,
                Message = "No available rooms at this moment",
                Suggestion = ""
            };
        }

        public async Task<List<RoomDto>> GetRooms()
        {
            var result = await _dbContext
                    .Rooms
                    .Include(x => x.Bookings)
                    .Select(x => new RoomDto 
                    {
                        Name = x.Name,
                        Capacity = x.Capacity,
                        Bookings = x.Bookings.Select(y => new BookingDto 
                        {
                            Name = y.Name,
                            StartTime = y.StartTime.ToString("o"),
                            EndTime = y.EndTime.ToString("o")
                        }).ToList()
                    }).ToListAsync();

            return result;
        }
    }
}

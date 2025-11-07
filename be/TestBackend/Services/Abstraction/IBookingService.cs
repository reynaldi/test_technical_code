using TestBackend.Dtos;

namespace TestBackend.Services.Abstraction
{
    public interface IBookingService
    {
        Task<List<RoomDto>> GetRooms();
        Task<ResponseDto> Book(BookingRequestDto bookingRequest);
    }
}

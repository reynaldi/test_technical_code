using Microsoft.AspNetCore.Mvc;
using TestBackend.Dtos;
using TestBackend.Services.Abstraction;

namespace TestBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;    
        }

        [HttpGet("rooms")]
        public async Task<IActionResult> Rooms()
        {
            var result = await _bookingService.GetRooms();
            return Ok(result);
        }

        [HttpPost("bookings")]
        public async Task<IActionResult> Bookings([FromBody] BookingRequestDto dto)
        {
            var result = await _bookingService.Book(dto);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}

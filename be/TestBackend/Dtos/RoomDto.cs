namespace TestBackend.Dtos
{
    public class RoomDto
    {
        public string Name { get; set; } = "";
        public int Capacity { get; set; }
        public List<BookingDto> Bookings { get; set; } = [];
    }
}

namespace TestBackend.Dtos
{
    public class BookingRequestDto
    {
        public string Name { get; set; } = "";
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public int People { get; set; }
    }
}

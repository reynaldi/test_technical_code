namespace TestBackend.Data.Model
{
    public class Booking
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int RoomId { get; set; }
        public Room Room { get; set; } = new();
    }
}

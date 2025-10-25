namespace BusinessObjects
{
    public class RoomInformation
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public string RoomDescription { get; set; }
        public int RoomMaxCapacity { get; set; }
        public int RoomStatus { get; set; } // 1 active, 2 deleted
        public decimal RoomPricePerDate { get; set; }
        public int RoomTypeID { get; set; }
    }
}

namespace HotelBookingCourseWork.Models
{
    public class EconomyRoom : Room
    {
        public EconomyRoom(int id, int capacity, double basePrice, string status)
            : base(id, capacity, basePrice, status)
        {
        }

        public override string GetCategory()
        {
            return "Economy";
        }
    }
}

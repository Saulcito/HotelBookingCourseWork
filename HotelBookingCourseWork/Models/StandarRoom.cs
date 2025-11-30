namespace HotelBookingCourseWork.Models
{
    public class StandardRoom : Room
    {
        public StandardRoom(int id, int capacity, double basePrice, string status)
            : base(id, capacity, basePrice, status)
        {
        }

        public override string GetCategory()
        {
            return "Standard";
        }
    }
}

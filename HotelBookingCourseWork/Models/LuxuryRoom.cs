namespace HotelBookingCourseWork.Models
{
    public class LuxuryRoom : Room
    {
        public LuxuryRoom(int id, int capacity, double basePrice, string status)
            : base(id, capacity, basePrice, status)
        {
        }

        public override string GetCategory()
        {
            return "Luxury";
        }

        public override double CalculatePrice(int nights)
        {
            return base.CalculatePrice(nights) * 1.2;
        }
    }
}

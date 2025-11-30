namespace HotelBookingCourseWork.Models
{
    public abstract class Room : IBookable, IExportable
    {
        public int Id { get; set; }
        public int Capacity { get; set; }
        public double BasePrice { get; set; }
        public string Status { get; set; }

        public Room(int id, int capacity, double basePrice, string status)
        {
            Id = id;
            Capacity = capacity;
            BasePrice = basePrice;
            Status = status;
        }

        public bool Book()
        {
            if (Status == "Free")
            {
                Status = "Booked";
                return true;
            }
            return false;
        }

        public bool CancelBooking()
        {
            if (Status == "Booked")
            {
                Status = "Free";
                return true;
            }
            return false;
        }

        public virtual double CalculatePrice(int nights)
        {
            return BasePrice * nights;
        }

        public abstract string GetCategory();

        public string Export()
        {
            return $"Room {Id}, Category: {GetCategory()}, Capacity: {Capacity}, Price: {BasePrice}, Status: {Status}";
        }
    }
}

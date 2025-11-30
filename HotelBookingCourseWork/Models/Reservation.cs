using System;

namespace HotelBookingCourseWork.Models
{
    public class Reservation : IExportable, IComparable<Reservation>
    {
        public Room Room { get; set; }
        public Guest Guest { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string Status { get; set; } 

        public Reservation(Room room, Guest guest, DateTime checkIn, DateTime checkOut)
        {
            Room = room;
            Guest = guest;
            CheckIn = checkIn;
            CheckOut = checkOut;
            Status = "Active";
        }

        // #N
        public int GetNights()
        {
            return (CheckOut - CheckIn).Days;
        }

        public int GetNights(bool includeLastDay)
        {
            return (CheckOut - CheckIn).Days + (includeLastDay ? 1 : 0);
        }

        //total
        public double GetTotalPrice()
        {
            int nights = GetNights();
            return Room.CalculatePrice(nights);
        }

        public string Export()
        {
            return $"Reservation: Room {Room.Id}, Guest {Guest.FullName}, {CheckIn:dd.MM.yyyy} - {CheckOut:dd.MM.yyyy}, Status: {Status}, Total: {GetTotalPrice()}";
        }

        public int CompareTo(Reservation other)
        {
            return this.CheckIn.CompareTo(other.CheckIn);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelBookingCourseWork.Models
{
    public class HotelManager
    {
        private List<Room> rooms = new List<Room>();
        private List<Reservation> reservations = new List<Reservation>();

        public IReadOnlyList<Room> Rooms => rooms;
        public IReadOnlyList<Reservation> Reservations => reservations;

        public void AddRoom(Room room)
        {
            rooms.Add(room);
        }

        public void AddReservation(Reservation reservation)
        {
            reservations.Add(reservation);
            reservation.Room.Book();   // ocupada
        }

        public IEnumerable<Room> GetFreeRooms()
        {
            return rooms.Where(r => r.Status == "Free");
        }

        public int GetTotalRooms()
        {
            return rooms.Count;
        }

        public int GetFreeRoomsCount()
        {
            return rooms.Count(r => r.Status == "Free");
        }

        public int GetBookedRoomsCount()
        {
            return rooms.Count(r => r.Status == "Booked");
        }

        public double GetTotalIncome()
        {
            return reservations.Sum(r => r.GetTotalPrice());
        }
    }
}

namespace HotelBookingCourseWork.Models
{
    public interface IBookable
    {
        bool Book();
        bool CancelBooking();
    }
}
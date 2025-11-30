namespace HotelBookingCourseWork.Models
{
    public class Guest : IExportable
    {
        public string FullName { get; set; }
        public string Contact { get; set; }

        public Guest(string fullName, string contact)
        {
            FullName = fullName;
            Contact = contact;
        }

        public string Export()
        {
            return $"Guest: {FullName}, Contact: {Contact}";
        }
    }
}

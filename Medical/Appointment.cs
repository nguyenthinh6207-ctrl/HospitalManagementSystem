using System;

namespace HospitalManagementSystem
{
    public class Appointment
    {
        public string AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public Appointment(string id, DateTime date, string reason, string status)
        {
            AppointmentId = id;
            AppointmentDate = date;
            Reason = reason;
            Status = status;
        }
        public void DisplayAppointment()
        {
            Console.WriteLine($" * Lich hen: {AppointmentId} | Ngay hen: {AppointmentDate.ToString("dd/MM/yyyy HH:mm")} | Ly do: {Reason} | Trang thai: {Status}");
        }
    }
}

using System;
using System.Collections.Generic;

namespace HospitalManagementSystem
{
    public class MedicalRecord
    {
        public string RecordId { get; set; }
        public string PatientName { get; set; }
        // Lưu kèm trạng thái bảo hiểm của bệnh nhân vào bệnh án để tính tiền sau này
        public bool PatientHasInsurance { get; set; }
        private List<Appointment> AppointmentHistory { get; set; }
        private List<Prescription> PrescriptionHistory { get; set; }
        public MedicalRecord(string recordId, string patientName, bool hasInsurance)
        {
            RecordId = recordId;
            PatientName = patientName;
            PatientHasInsurance = hasInsurance;
            AppointmentHistory = new List<Appointment>();
            PrescriptionHistory = new List<Prescription>();
        }
        public void CreateAppointment(string id, DateTime date, string reason, string status)
        {
            AppointmentHistory.Add(new Appointment(id, date, reason, status));
        }
        public Prescription CreatePrescription(string id, string doctorName)
        {
            Prescription pres = new Prescription(id, doctorName);
            PrescriptionHistory.Add(pres);
            return pres;
        }
        public List<Prescription> GetPrescriptions()
        {
            return PrescriptionHistory;
        }

        // SỬA LỖI: Tính tổng tiền thuốc của TẤT CẢ đơn thuốc trong hồ sơ,
        // thay vì chỉ lấy đơn thuốc đầu tiên như code cũ.
        public decimal GetTotalMedicineCostAllPrescriptions()
        {
            decimal total = 0;
            foreach (var pres in PrescriptionHistory)
                total += pres.GetTotalMedicineCost();
            return total;
        }

        public void DisplayMedicalRecord()
        {
            Console.WriteLine("=========================================================================");
            Console.WriteLine($"HO SO BENH AN DIEN TU - BENH NHAN: {PatientName.ToUpper()} | MA SO: {RecordId}");
            Console.WriteLine($"Che do bao hiem: {(PatientHasInsurance ? "CO BAO HIEM Y TE (Giam 80%)" : "KHONG CO BAO HIEM (Tinh 100%)")}");
            Console.WriteLine("=========================================================================");
            Console.WriteLine("\n[LICH SU CAC CUOC HEN KHAM]");
            foreach (var app in AppointmentHistory) app.DisplayAppointment();
            Console.WriteLine("\n[LICH SU KE DON THUOC CHI TIET]");
            foreach (var pres in PrescriptionHistory)
            {
                pres.DisplayPrescription();
                Console.WriteLine();
            }
            Console.WriteLine("=========================================================================");
        }
    }
}

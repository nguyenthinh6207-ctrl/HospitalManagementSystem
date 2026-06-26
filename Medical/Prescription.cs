using System;
using System.Collections.Generic;

namespace HospitalManagementSystem
{
    public class Prescription
    {
        public string PrescriptionId { get; set; }
        public DateTime DatePrescribed { get; set; }
        public string DoctorName { get; set; }
        private List<Medicine> Medicines { get; set; }
        public Prescription(string id, string doctorName)
        {
            PrescriptionId = id;
            DoctorName = doctorName;
            DatePrescribed = DateTime.Now;
            Medicines = new List<Medicine>();
        }
        public void AddMedicine(string id, string name, string dosage, decimal price)
        {
            Medicines.Add(new Medicine(id, name, dosage, price));
        }
        public decimal GetTotalMedicineCost()
        {
            decimal total = 0;
            foreach (var med in Medicines) total += med.Price;
            return total;
        }
        public void DisplayPrescription()
        {
            Console.WriteLine($" * Don thuoc: {PrescriptionId} | Bac si ke: {DoctorName} | Ngay: {DatePrescribed.ToString("dd/MM/yyyy")}");
            foreach (var med in Medicines) med.DisplayMedicineInfo();
        }
    }
}

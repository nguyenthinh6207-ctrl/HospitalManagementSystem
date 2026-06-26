using System;

namespace HospitalManagementSystem
{
    // =========================================================================
    // CODE CỦA CHÂU TRỌNG ĐẠT (STT 2) - Đóng gói & Kế thừa phân cấp
    // =========================================================================
    public class Patient : User
    {
        private string medicalHistory;
        // Thuộc tính kiểm tra xem bệnh nhân có Bảo hiểm y tế hay không
        public bool HasInsurance { get; set; }

        public Patient(string id, string fullName, int age, string medicalHistory, bool hasInsurance) : base(id, fullName, age)
        {
            this.medicalHistory = medicalHistory;
            this.HasInsurance = hasInsurance;
        }
        public string MedicalHistory { get { return medicalHistory; } set { medicalHistory = value; } }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Benh su: {MedicalHistory} | Bao hiem: {(HasInsurance ? "Co BHYT" : "Khong co BHYT")}");
        }
    }
}

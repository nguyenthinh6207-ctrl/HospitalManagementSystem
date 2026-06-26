using System;

namespace HospitalManagementSystem
{
    public class Invoice
    {
        public string InvoiceId { get; set; }
        public string PatientName { get; set; }
        public decimal ConsultationFee { get; set; } = 150000;
        public decimal MedicineCost { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsInsured { get; set; }

        // SỬA LỖI: Constructor giờ nhận TỔNG tiền thuốc (decimal) đã được tính
        // sẵn từ TẤT CẢ đơn thuốc trong hồ sơ, thay vì chỉ nhận 1 Prescription
        // (code cũ chỉ tính được đơn thuốc đầu tiên).
        public Invoice(string invoiceId, string patientName, decimal medicineCost, bool isInsured)
        {
            InvoiceId = invoiceId;
            PatientName = patientName;
            IsInsured = isInsured;

            // Tính giá gốc trước
            ConsultationFee = 150000;
            MedicineCost = medicineCost;

            // XỬ LÝ BẢO HIỂM: Nếu có bảo hiểm y tế, giảm hẳn 80% tổng chi phí
            if (IsInsured)
            {
                TotalAmount = (ConsultationFee + MedicineCost) * 0.2m; // Chỉ cần trả 20% còn lại
            }
            else
            {
                TotalAmount = ConsultationFee + MedicineCost; // Trả 100%
            }
        }

        public void PrintInvoice(IPayment paymentMethod)
        {
            Console.WriteLine("\n=========================================================================");
            Console.WriteLine($"                      HOA DON VIEN PHI: {InvoiceId}                      ");
            Console.WriteLine("=========================================================================");
            Console.WriteLine($"Khach hang / Benh nhan: {PatientName}");
            Console.WriteLine($"* Phi kham goc: {ConsultationFee:N0} VND");
            Console.WriteLine($"* Tien thuoc goc (tat ca don thuoc): {MedicineCost:N0} VND");
            Console.WriteLine($"-------------------------------------------------------------------------");
            if (IsInsured)
            {
                Console.WriteLine($"[Bao hiem y te ho tro chi tra: 80%]");
                Console.WriteLine($"TONG CHI PHI BENH NHAN CAN TRA (20%): {TotalAmount:N0} VND");
            }
            else
            {
                Console.WriteLine($"[Khong dung Bao hiem y te]");
                Console.WriteLine($"TONG CHI PHI BENH NHAN CAN TRA (100%): {TotalAmount:N0} VND");
            }
            Console.WriteLine("-------------------------------------------------------------------------");
            paymentMethod.ProcessPayment(TotalAmount);
            Console.WriteLine("=========================================================================\n");
        }
    }
}

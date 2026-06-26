using System;

namespace HospitalManagementSystem
{
    // =========================================================================
    // CODE CỦA HUỲNH THÀNH ĐẠT (STT 3) - Cấu trúc chứa đựng (Composition) y tế
    // =========================================================================
    public class Medicine
    {
        public string MedicineId { get; set; }
        public string Name { get; set; }
        public string Dosage { get; set; }
        public decimal Price { get; set; }
        public Medicine(string id, string name, string dosage, decimal price)
        {
            MedicineId = id;
            Name = name;
            Dosage = dosage;
            Price = price;
        }
        public void DisplayMedicineInfo()
        {
            Console.WriteLine($"  + Thuoc: {Name} (Ma: {MedicineId}) | Lieu luong: {Dosage} | Gia: {Price:N0} VND");
        }
    }
}

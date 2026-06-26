using System;
using System.Collections.Generic;

namespace HospitalManagementSystem
{
    // =========================================================================
    // HÀM MAIN TOÀN NĂNG - QUẢN LÝ ĐỘNG BỆNH NHÂN, THUỐC VÀ BẢO HIỂM
    // =========================================================================
    public class Program
    {
        public static void Main(string[] args)
        {
            List<MedicalRecord> danhSachBenhAn = new List<MedicalRecord>();
            Doctor bacSi = new Doctor("BS-007", "Nguyen Minh Tuan", 45, "Khoa Noi", "Tieu hoa");

            string luaChon = "";
            while (luaChon != "3")
            {
                Console.WriteLine("\n=== HE THONG QUAN LY BENH VIEN (MENU) ===");
                Console.WriteLine("1. Nhap thong tin, ke don thuoc & Check Bao hiem");
                Console.WriteLine("2. Hien thi danh sach ho so benh an & Hoa don vien phi");
                Console.WriteLine("3. Thoat chuong trinh");
                Console.Write("Nhap lua chon cua ban (1-3): ");
                luaChon = Console.ReadLine();

                if (luaChon == "1")
                {
                    Console.WriteLine("\n--- NHAP THONG TIN BENH NHAN MOI ---");
                    Console.Write("Nhap Ma so benh nhan (Vi du: BN-01): ");
                    string id = Console.ReadLine();

                    Console.Write("Nhap Ho va ten benh nhan: ");
                    string ten = Console.ReadLine();

                    Console.Write("Nhap Tuoi benh nhan: ");
                    int tuoi = int.Parse(Console.ReadLine());

                    Console.Write("Nhap Tieu su / Trieu chung benh: ");
                    string benhSu = Console.ReadLine();

                    // HỎI VỀ BẢO HIỂM Y TẾ
                    Console.Write("Benh nhan co Bao hiem y te khong? (Bam 'y' neu co, phim khac neu khong): ");
                    string bhChoice = Console.ReadLine();
                    bool coBaoHiem = (bhChoice.ToLower() == "y");

                    // Khởi tạo đối tượng có thêm thuộc tính bảo hiểm
                    Patient p = new Patient(id, ten, tuoi, benhSu, coBaoHiem);
                    MedicalRecord record = new MedicalRecord("BA-" + id, p.FullName, p.HasInsurance);
                    record.CreateAppointment("LH-" + id, DateTime.Now, p.MedicalHistory, "Da hoan thanh");

                    Prescription pres = record.CreatePrescription("DT-" + id, bacSi.FullName);

                    string nhapTiepThuoc = "y";
                    int sttThuoc = 1;
                    Console.WriteLine("\n--- TIEN HANH KE DON THUOC CHI TIET ---");
                    while (nhapTiepThuoc.ToLower() == "y")
                    {
                        Console.WriteLine($"\n> Nhap vien thuoc thu {sttThuoc}:");
                        Console.Write("  + Ten thuoc: ");
                        string tenThuoc = Console.ReadLine();
                        Console.Write("  + Lieu luong su dung: ");
                        string lieuLuong = Console.ReadLine();
                        Console.Write("  + Gia tien goc (VND): ");
                        decimal giaThuoc = decimal.Parse(Console.ReadLine());

                        pres.AddMedicine($"MED-0{sttThuoc}", tenThuoc, lieuLuong, giaThuoc);
                        sttThuoc++;

                        Console.Write("Ban co muon ke them thuoc khong? (Bam 'y' de tiep tuc, phim khac de dung): ");
                        nhapTiepThuoc = Console.ReadLine();
                    }

                    danhSachBenhAn.Add(record);
                    Console.WriteLine($"\n=> Da tao thanh cong ho so cho benh nhan: {ten}!");
                }
                else if (luaChon == "2")
                {
                    if (danhSachBenhAn.Count == 0)
                    {
                        Console.WriteLine("\n[Thong bao] He thong chua co du lieu benh nhan. Vui long chon 1 de nhap!");
                    }
                    else
                    {
                        Console.WriteLine("\n--- TOAN BO HO SO VA HOA DON TRONG HE THONG ---");
                        foreach (var record in danhSachBenhAn)
                        {
                            // 1. In bệnh án y tế (Có hiển thị chế độ bảo hiểm)
                            record.DisplayMedicalRecord();

                            // 2. SỬA LỖI: Tính tổng tiền thuốc từ TẤT CẢ đơn thuốc
                            // (truoc day chi lay don dau tien GetPrescriptions()[0])
                            decimal tongTienThuoc = record.GetTotalMedicineCostAllPrescriptions();
                            Invoice hoaDon = new Invoice("HD-" + record.RecordId, record.PatientName, tongTienThuoc, record.PatientHasInsurance);

                            IPayment phuongThuc = new CashPayment();
                            hoaDon.PrintInvoice(phuongThuc);
                        }
                    }
                }
                else if (luaChon == "3")
                {
                    Console.WriteLine("\nDa thoat he thong. Tam biet!");
                }
                else
                {
                    Console.WriteLine("\nLua chon sai quy cach, vui long nhap lai!");
                }
            }
        }
    }
}

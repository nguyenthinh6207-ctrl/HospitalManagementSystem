# Hospital Management System
**Bài tập lớn nhóm 5 - Lập trình hướng đối tượng (OOP) - C#**

## Mô tả
Hệ thống quản lý bệnh viện cho phép quản lý hồ sơ bệnh nhân, lịch hẹn khám, đơn thuốc và hóa đơn viện phí. Hỗ trợ kiểm tra bảo hiểm y tế (BHYT) để tự động tính toán mức chi phí (giảm 80% nếu có BHYT).

## Cấu trúc project

```
HospitalManagementSystem/
│
├── Models/                   # Lớp nền tảng trừu tượng (Thịnh - Leader)
│   └── User.cs               # Abstract class User
│
├── Entities/                 # Kế thừa & Đóng gói (Châu Trọng Đạt)
│   ├── Patient.cs
│   ├── Staff.cs
│   └── Doctor.cs
│
├── Medical/                  # Composition y tế (Huỳnh Thành Đạt)
│   ├── Medicine.cs
│   ├── Prescription.cs
│   ├── Appointment.cs
│   └── MedicalRecord.cs
│
├── Payment/                  # Đa hình Interface (Nguyễn Hữu Trí)
│   ├── IPayment.cs
│   ├── CashPayment.cs
│   ├── CardPayment.cs
│   └── Invoice.cs
│
├── Program.cs                # Hàm Main - menu điều khiển
└── HospitalManagementSystem.csproj
```

## Các nguyên lý OOP áp dụng
- **Encapsulation**: private fields + property get/set có kiểm soát
- **Inheritance**: User (abstract) → Patient/Staff → Doctor (3 tầng)
- **Polymorphism**: virtual/override DisplayInfo() + interface IPayment
- **Abstraction**: abstract class User + interface IPayment
- **Composition**: MedicalRecord ◇ Appointment/Prescription ◇ Medicine

## Thành viên nhóm
| STT | Họ tên | Phụ trách |
|-----|--------|-----------|
| 1 | Nguyễn Hữu Phúc Thịnh (Leader) | Abstract class User, ráp nối hệ thống |
| 2 | Châu Trọng Đạt | Patient, Staff, Doctor - Kế thừa & Đóng gói |
| 3 | Huỳnh Thành Đạt | Medicine, Prescription, Appointment, MedicalRecord - Composition |
| 4 | Nguyễn Hữu Trí | IPayment, CashPayment, CardPayment, Invoice - Đa hình |

## Cách chạy
1. Mở file `HospitalManagementSystem.csproj` bằng Visual Studio
2. Bấm **Run** (F5) hoặc `dotnet run` trong terminal
3. Chọn menu: **1** để nhập bệnh nhân, **2** để xem hồ sơ & hóa đơn, **3** để thoát

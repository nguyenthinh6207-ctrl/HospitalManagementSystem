using System;

namespace HospitalManagementSystem
{
    // =========================================================================
    // CODE CỦA NGUYỄN HỮU PHÚC THỊNH (STT 1 - Leader) - Lớp nền tảng trừu tượng User
    // =========================================================================
    // Đánh dấu abstract: không thể tạo trực tiếp đối tượng User, chỉ dùng làm
    // nền tảng chung cho các lớp con (Patient, Staff, Doctor) -> thể hiện
    // nguyên lý Abstraction (Trừu tượng hóa).
    public abstract class User
    {
        private string id;
        private string fullName;
        private int age;

        public User(string id, string fullName, int age)
        {
            this.id = id;
            this.fullName = fullName;
            Age = age;
        }

        public string Id { get { return id; } set { id = value; } }
        public string FullName { get { return fullName; } set { fullName = value; } }
        public int Age { get { return age; } set { if (value > 0) age = value; } }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id} | Ten: {FullName} | Tuoi: {Age}");
        }
    }
}

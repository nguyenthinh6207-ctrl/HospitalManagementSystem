using System;

namespace HospitalManagementSystem
{
    public class Doctor : Staff
    {
        private string specialization;
        public Doctor(string id, string fullName, int age, string department, string specialization)
            : base(id, fullName, age, department)
        {
            this.specialization = specialization;
        }
        public string Specialization { get { return specialization; } set { specialization = value; } }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Chuyen khoa: {Specialization}");
        }
    }
}

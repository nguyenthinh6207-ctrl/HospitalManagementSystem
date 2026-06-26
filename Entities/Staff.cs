using System;

namespace HospitalManagementSystem
{
    public class Staff : User
    {
        private string department;
        public Staff(string id, string fullName, int age, string department) : base(id, fullName, age)
        {
            this.department = department;
        }
        public string Department { get { return department; } set { department = value; } }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Bo phan lam viec: {Department}");
        }
    }
}

using System;

namespace HospitalManagementSystem
{
    public class CardPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"   --> [Thanh toan qua The/Banking]: Giao dich chuyen khoan {amount:N0} VND thanh cong.");
        }
    }
}

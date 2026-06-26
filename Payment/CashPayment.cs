using System;

namespace HospitalManagementSystem
{
    public class CashPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"   --> [Thanh toan Tien mat]: Da thu {amount:N0} VND truc tiep tai quay vien phi.");
        }
    }
}

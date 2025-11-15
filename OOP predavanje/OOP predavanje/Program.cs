using OOP_predavanje.FinalTask.Solution;

namespace OOP_predavanje
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== STARI PROGRAM ===");
            var oldPaypal = new PaymentProcessor("paypal", 100, "user@example.com");
            if (oldPaypal.validatePayment())
            {
                oldPaypal.processPayment();
                oldPaypal.storePayment();
                oldPaypal.generateReceipt();
                oldPaypal.sendReceipt();
                Console.WriteLine($"Fees: {oldPaypal.calculateFees()} eur");
            }

            Console.WriteLine();

            var oldBank = new PaymentProcessor("bankPayment", 10, "HR10000");
            if (oldBank.validatePayment())
            {
                oldBank.processPayment();
                oldBank.storePayment();
                oldBank.generateReceipt();
                oldBank.sendReceipt();
                Console.WriteLine($"Fees: {oldBank.calculateFees()} eur");

            }
            Console.WriteLine();

            
        }
    }
}

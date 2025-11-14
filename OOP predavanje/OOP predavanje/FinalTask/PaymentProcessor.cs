public class PaymentProcessor
{
    List<object> listOfBankTransferPayments = new List<object>();
    List<object> listOfPayPalPayments = new List<object>();

    string paymentType;
    int amount;
    string IBAN;
    string paypalEmail;

    public PaymentProcessor(string paymentType, int amount, string IBAN, string paypalEmail)
    {
        this.paymentType = paymentType;
        this.amount = amount;
        this.IBAN = IBAN;
        this.paypalEmail = paypalEmail;
    }

    public PaymentProcessor(string paymentType, int amount, string identifier)
    {
        this.paymentType = paymentType;
        this.amount = amount;

        if (paymentType == "paypal")
            this.paypalEmail = identifier;
        else
            this.IBAN = identifier;
    }


    public void storePayment()
    {
        if (paymentType == "paypal")
        {
            listOfPayPalPayments.Add(this);
        }
        else
        {
            listOfBankTransferPayments.Add(this);
        }
    }

    public void processPayment()
    {
        if (paymentType == "paypal")
        {
            Console.WriteLine("Processing PayPal payment for: " + paypalEmail);
            // neka logika za paypal
        }
        else if (paymentType == "banktransfer")
        {
            Console.WriteLine("Processing Bank Transfer for IBAN: " + IBAN);
            // neka logika za bank transfer
        }
    }

    public bool validatePayment()
    {
        if(paymentType == "paypal")
        {
            return !string.IsNullOrEmpty(paypalEmail);
        }
     
        return !string.IsNullOrEmpty(IBAN) && amount > 0;
    }

    public double calculateFees()
    {
        if(paymentType == "paypal")
        {
            return amount * 0.03;
        }
       
        return 5.0; 
    }
    public void cancelPayment()
    {
        if (paymentType == "paypal")
        {
            Console.WriteLine("Cancelling paypal payment.");
            // neka logika
        }

        // neka logika za bank transfer
    }

    public void generateReceipt()
    {
        Console.WriteLine("Generating receipt for " + paymentType + " payment.");
    }

    public void sendReceipt()
    {
        Console.WriteLine("Sending receipt via email.");
    }
}


using System;


interface IPayable
{
    decimal Amount { get; }
    void Pay();
}


abstract class Payment : IPayable, IComparable<Payment>
{
    public decimal Amount { get; }

    public static decimal TotalPaid = 0;

    public Payment(decimal amount)
    {
        Amount = amount;
    }

    public abstract void Pay();

    public int CompareTo(Payment other)
    {
        return Amount.CompareTo(other.Amount);
    }
}


class CreditCard : Payment
{
    public CreditCard(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Credit Card payment: {Amount:F2} TL");
        TotalPaid += Amount;
    }
}


class Cash : Payment
{
    public Cash(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Cash payment: {Amount:F2} TL");
        TotalPaid += Amount;
    }
}


class MobileWallet : Payment
{
    public MobileWallet(decimal amount) : base(amount) { }

    public override void Pay()
    {
        Console.WriteLine($"Mobile Wallet payment: {Amount:F2} TL");
        TotalPaid += Amount;
    }
}


class Program
{
    static void Main()
    {
        Payment[] payments =
        {
            new CreditCard(1500),
            new Cash(500),
            new MobileWallet(1000)
        };

        Array.Sort(payments);

        foreach (Payment p in payments)
        {
            p.Pay();
        }

        Console.WriteLine($"Total Paid: {Payment.TotalPaid:F2} TL");
    }
}

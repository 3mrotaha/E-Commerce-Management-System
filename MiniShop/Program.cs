using System;
using System.Diagnostics;
using System.Text;
using Data.Context;
using Data.Entities;
using Data.Repositories;
using Microsoft.Extensions.Logging;

namespace MinishopUi;

public class Program
{
    static void PrintStars(int filled, int total)
    {
        const char filledStar = '\u2605'; // ★
        const char emptyStar = '\u2606'; // ☆

        for (int i = 0; i < total; i++)
        {
            Console.Write(i < filled ? filledStar : emptyStar);
        }

        Console.WriteLine();
    }


    static void Main(string[] args)
    {

        Console.OutputEncoding = Encoding.UTF8;


        MiniShopContextFactory contextFactory = new MiniShopContextFactory();
        using (var context = contextFactory.CreateDbContext(args))
        {
            // payment method (credit card with wrong card number format (testing validation))
            //CreditCardPayment cc = new CreditCardPayment()
            //{
            //    CardNumber = "ekjfr11123",
            //    ExpirationDate = DateTime.Now.AddDays(2000),
            //    CustomerId = 2001,
            //};

            //context.PaymentMethods.Add(cc);

            //context.SaveChanges();

            Console.Read();
        }
    }
}
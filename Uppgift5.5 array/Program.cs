using System;

namespace Uppgift5._5_array
{
    internal class Program
    {
        static void Main(string[] args)
        {


            string[] svar = {"Ja", "Nej", "Kanske", "meh!", "nah",
"okej", "säkert", "nej det kommer inte gå", "möjligtviss", "yea"};
            Random slump = new Random();

            string fråga = "";

            while (fråga != "a")
            {
                Console.WriteLine("ställ en fårga til The MAGIC 8 ball (a=avsluta)");
                fråga = Console.ReadLine();

                if (fråga == "a")
                {
                    break;
                }

                Console.WriteLine(svar[slump.Next(0, svar.Length)]);

            }
        }
    }
}

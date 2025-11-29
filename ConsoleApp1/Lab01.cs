using System;

namespace ConsoleApp1
{
    internal class Lab01
    {
        ///<summary>
        /// Zadanie 1 – wyznaczenie pierwiastków równania kwadratowego
        ///</summary>
        public void Zadanie1()
        {
            double delta, x1, x2;

            Console.WriteLine("Podaj wartość a = ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Podaj wartość b = ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Podaj wartość c = ");
            double c = Convert.ToDouble(Console.ReadLine());

            if (a != 0)
            {
                delta = (b * b) - (4 * a * c);

                Console.WriteLine($"Delta = {delta:F2}");

                if (delta < 0)
                {
                    Console.WriteLine("Brak rozwiązania w zbiorze liczb rzeczywistych");
                }
                else if (delta > 0)
                {
                    x1 = (-b - Math.Sqrt(delta)) / (2 * a);
                    x2 = (-b + Math.Sqrt(delta)) / (2 * a);

                    Console.WriteLine($"Dwa rozwiązania: x1 = {x1:F2}, x2 = {x2:F2}");
                }
                else
                {
                    x1 = -b / (2 * a);
                    Console.WriteLine($"Jedno rozwiązanie: x = {x1:F2}");
                }
            }
            else
            {
                Console.WriteLine("To nie jest równanie kwadratowe (a = 0)");
            }
        }
    }
}

using System;

namespace ConsoleApp1
{
    internal class Lab04
    {
        ///<summary>
        /// Zadanie 4 – pętla nieskończona pobierająca liczby całkowite.
        /// Zatrzymanie po podaniu liczby mniejszej od 0 (użycie break).
        ///</summary>
        public void Zadanie4()
        {
            Console.WriteLine("Wprowadzaj liczby całkowite. Podanie liczby < 0 zakończy działanie.\n");

            while (true)
            {
                Console.Write("Podaj liczbę: ");

                if (!int.TryParse(Console.ReadLine(), out int liczba))
                {
                    Console.WriteLine("Błędne dane. Spróbuj ponownie.\n");
                    continue;
                }

                if (liczba < 0)
                {
                    Console.WriteLine("\nPodano liczbę mniejszą od zera. Zatrzymuję program.");
                    break;
                }

                Console.WriteLine($"Wpisałeś: {liczba}\n");
            }
        }
    }
}

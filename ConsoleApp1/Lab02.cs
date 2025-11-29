using System;

namespace ConsoleApp1
{
    internal class Lab02
    {
        ///<summary>
        /// Zadanie 2 – Wczytanie n liczb i obliczenie:
        /// suma, iloczyn, średnia, minimalna, maksymalna
        ///</summary>
        public void Zadanie2()
        {
            Console.WriteLine("Podaj liczbę elementów tablicy: ");

            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Błędne dane. Ilość elementów musi być dodatnia.");
                return;
            }

            double[] arr = new double[n];

            // Wczytywanie liczb od użytkownika
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Podaj liczbę nr {i + 1}: ");

                if (!double.TryParse(Console.ReadLine(), out arr[i]))
                {
                    Console.WriteLine("Błędne dane. Przerywam.");
                    return;
                }
            }

            // Obliczenia
            double suma = 0;
            double iloczyn = 1;
            double min = arr[0];
            double max = arr[0];

            for (int i = 0; i < arr.Length; i++)
            {
                suma += arr[i];
                iloczyn *= arr[i];

                if (arr[i] < min) min = arr[i];
                if (arr[i] > max) max = arr[i];
            }

            double srednia = suma / n;

            Console.WriteLine("\n===== Wyniki obliczeń =====");
            Console.WriteLine($"Suma: {suma:F2}");
            Console.WriteLine($"Iloczyn: {iloczyn:F2}");
            Console.WriteLine($"Średnia: {srednia:F2}");
            Console.WriteLine($"Minimum: {min:F2}");
            Console.WriteLine($"Maksimum: {max:F2}");

            Console.WriteLine("\nElementy tablicy:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"arr[{i}] = {arr[i]:F2}");
            }
        }
    }
}

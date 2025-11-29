using System;

namespace ConsoleApp1
{
    internal class Lab05
    {
        ///<summary>
        /// Zadanie 5 – wprowadzanie n liczb oraz sortowanie ich metoda babelkowa
        ///</summary>
        public void Zadanie5()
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
                Console.Write($"Podaj liczbe nr {i + 1}: ");

                if (!double.TryParse(Console.ReadLine(), out arr[i]))
                {
                    Console.WriteLine("bledne dane. Przerywam.");
                    return;
                }
            }

            Console.WriteLine("\nTablica przed sortowaniem:");
            WyswietlTablice(arr);

            // Sortowanie metodą bąbelkową (bubble sort)
            BubbleSort(arr);

            Console.WriteLine("\nTablica po sortowaniu rosnącym (bubble sort):");
            WyswietlTablice(arr);
        }

        /// <summary>
        /// Sortowanie tablicy metodą bąbelkową (rosnąco).
        /// </summary>
        /// <param name="arr">Tablica do posortowania.</param>
        private void BubbleSort(double[] arr)
        {
            int n = arr.Length;
            bool zamiana;

            // klasyczny bubble sort
            do
            {
                zamiana = false;
                for (int i = 0; i < n - 1; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        double temp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = temp;
                        zamiana = true;
                    }
                }
                // po każdej pełnej iteracji największy element jest „na końcu”
                // można by zmniejszać n, ale dla prostoty zostawiamy tak
            } while (zamiana);
        }

        /// <summary>
        /// Pomocnicze wyświetlanie elementów tablicy.
        /// </summary>
        private void WyswietlTablice(double[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"arr[{i}] = {arr[i]:F2}");
            }
        }
    }
}

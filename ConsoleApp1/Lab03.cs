using System;

namespace ConsoleApp1
{
    internal class Lab03
    {
        ///<summary>
        /// Zadanie 3 – wyświetlanie liczb od 20 do 0
        /// z pominięciem: 2, 6, 9, 15, 19 (uzywajacac continue).
        ///</summary>
        public void Zadanie3()
        {
            Console.WriteLine("Liczby od 20 do 0 z pominięciem {2, 6, 9, 15, 19}:\n");

            for (int i = 20; i >= 0; i--)
            {
                // jesli liczba jest jednaa z zakazanych to pomijamy ją
                if (i == 2 || i == 6 || i == 9 || i == 15 || i == 19)
                {
                    continue;   // i robimy kolejna iteracje
                }

                Console.Write(i + " ");
            }

            Console.WriteLine(); // nowa linia na końcu
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_Generics_Variant5
{
    class Program
    {
        // ----------------------- PRIMERA TAREA

        class LimitedCollection<T>
        {
            private T[] items;
            private int count;

            public LimitedCollection(int capacity)
            {
                if (capacity <= 0)
                    throw new ArgumentException("La capacidad debe ser mayor que cero.");

                items = new T[capacity];
                count = 0;
            }

            public void Add(T item)
            {
                if (count >= items.Length)
                {
                    Console.WriteLine("Collection overflow. Cannot add more elements.");
                    return;
                }

                items[count] = item;
                count++;
            }

            public void PrintAll()
            {
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine(items[i]);
                }
            }
        }


        // ----------------------- SEGUNDA TAREA

        static class ListUtils
        {
            public static List<T> ReverseList<T>(List<T> list)
            {
                if (list == null)
                    throw new ArgumentNullException(nameof(list), "La lista no puede ser nula.");

                List<T> reversed = new List<T>(list.Count);

                for (int i = list.Count - 1; i >= 0; i--)
                {
                    reversed.Add(list[i]);
                }

                return reversed;
            }
        }


        static void Main()
        {
            // Prueba de LimitedCollection (Primera Tarea)
            LimitedCollection<int> collection = new LimitedCollection<int>(3);
            collection.Add(1);
            collection.Add(2);
            collection.Add(3);
            collection.Add(4);  // Mensaje de overflow esperado

            Console.WriteLine("Contenido de LimitedCollection:");
            collection.PrintAll();

            Console.WriteLine();

            // Prueba de ReverseList (Segunda Tarea)
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            List<int> reversedNumbers = ListUtils.ReverseList(numbers);

            Console.WriteLine("Lista original:");
            Console.WriteLine(string.Join(", ", numbers));
            Console.WriteLine("Lista invertida:");
            Console.WriteLine(string.Join(", ", reversedNumbers));

            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }
    }
}

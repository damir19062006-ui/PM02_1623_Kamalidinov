using System;

namespace TransportTask
{
    class Program
    {
        static void Main(string[] args)
        {
            // Запасы складов
            int[] supply = { 40, 22, 38 };

            // Потребности магазинов
            int[] demand = { 20, 15, 35, 30 };

            // Стоимость перевозки
            int[,] cost =
            {
{ 5, 4, 6, 3 },
{ 7, 3, 3, 2 },
{ 9, 5, 2, 6 }
};

            int m = supply.Length;
            int n = demand.Length;

            int[,] plan = new int[m, n];

            int i = 0;
            int j = 0;

            int[] supplyCopy = (int[])supply.Clone();
            int[] demandCopy = (int[])demand.Clone();

            // Метод северо-западного угла
            while (i < m && j < n)
            {
                int x = Math.Min(supplyCopy[i], demandCopy[j]);

                plan[i, j] = x;

                supplyCopy[i] -= x;
                demandCopy[j] -= x;

                if (supplyCopy[i] == 0)
                    i++;
                else
                    j++;
            }

            Console.WriteLine("ОПОРНЫЙ ПЛАН ПЕРЕВОЗОК");
            Console.WriteLine();

            Console.Write("\tМ1\tМ2\tМ3\tМ4\n");

            for (i = 0; i < m; i++)
            {
                Console.Write("С" + (i + 1) + "\t");

                for (j = 0; j < n; j++)
                {
                    Console.Write(plan[i, j] + "\t");
                }

                Console.WriteLine();
            }

            int totalCost = 0;

            for (i = 0; i < m; i++)
            {
                for (j = 0; j < n; j++)
                {
                    totalCost += plan[i, j] * cost[i, j];
                }
            }

            Console.WriteLine();
            Console.WriteLine("Стоимость перевозки = " + totalCost);

            Console.ReadKey();
        }
    }
}
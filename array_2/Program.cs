using System.Numerics;

namespace array_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task 3");

            double[] A = new double[5];
            double[,] B = new double[3, 4];

            Console.WriteLine("Enter 5 numbers for array A (separeted by space) :: ");
            string[] input = Console.ReadLine().Split(' ');
            for (int i = 0; i < 5; i++)
            {
                A[i] = Convert.ToDouble(input[i]);
            }

            Random random = new Random();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    B[i, j] = random.Next(1, 10);
                }
            }

            Console.WriteLine("\n -- Array A -- ");
            for (int i = 0; i < 5; i++)
            {
                Console.Write(A[i] + " ");
            }

            Console.WriteLine("\n -- Array B -- ");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Console.Write(B[i,j] + "\t");
                }
                Console.WriteLine();
            }

            double max = A[0];
            double min = A[0];
            double sum = 0;
            double product = 1;
            double sumEven = 0;
            double sumOdd = 0;

            for (int i = 0; i < 5; i++)
            {
                if (A[i] > max) max = A[i];
                if (A[i] < min) min = A[i];

                sum += A[i];
                product *= A[i];

                if (A[i] % 2 == 0)
                    sumEven += A[i];
            }

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (B[i, j] > max) max = B[i, j];
                    if (B[i, j] < min) min = B[i, j];

                    sum += B[i, j];
                    product += B[i, j];

                    if (j % 2 == 0)
                        sumOdd += B[i, j];
                }
            }

            Console.WriteLine("\n -- Results -- ");
            Console.WriteLine($"Max number :: {max}");
            Console.WriteLine($"Min number :: {min}");
            Console.WriteLine($"Sum of numbers :: {sum}");
            Console.WriteLine($"Product of numbers :: {product}");
            Console.WriteLine($"Sum of even numbers in A :: {sumEven}");
            Console.WriteLine($"Sum of odd numbers in B :: {sumOdd}");

            Console.WriteLine("\nTask 4");
            int[,] array2 = new int[5, 5];
            Random rand = new Random();

            Console.WriteLine("-- Array -- ");
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    array2[i, j] = rand.Next(-100, 100);
                    Console.Write($"{array2[i,j],5}");
                }
                Console.WriteLine();
            }

            int minimal = array2[0, 0], maximum = array2[0, 0];
            int minIndex = 0, maxIndex = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    int index = i * 5 + j;

                    if (array2[i,j]<minimal)
                    {
                        minimal = array2[i, j];
                        minIndex = index;
                    }

                    if (array2[i,j] > maximum)
                    {
                        maximum = array2[i, j];
                        maxIndex = index;
                    }
                }
            }

            int start = Math.Min(minIndex, maxIndex);
            int end = Math.Max(minIndex, maxIndex);
            int summary = 0;

            for (int q = start+1; q < end; q++)
            {
                int row = q / 5;
                int col = q % 5;
                summary += array2[row, col];
            }

            Console.WriteLine($"\nMin element :: {minimal}");
            Console.WriteLine($"Max element :: {maximum}");
            Console.WriteLine($"Summary :: {summary}");
        }
    }
}

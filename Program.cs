//Assignment 5.4.2

//Write a C# Sharp program to find the sum of the right diagonals of a matrix.

using System;

class Assignment5_4_2
{
    static void Main()
    {
        Console.Write("input the size of the square matrix: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[,] matrix = new int[n, n]; //2D array  n x n


        Console.WriteLine("Input elements in the first matrix: ");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write("element - [{0}], [{1}] : ", i, j);
                matrix[i, j] = Convert.ToInt32(Console.ReadLine());
            }
        }

        Console.WriteLine("The matrix is : ");
        for (int i = 0; i < n; i++) //row
        {
            for (int j = 0; j < n; j++) //col
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
        int sum = 0;
        for (int i = 0; i < n; i++)
        {
            int j = n - 1 - i;
            sum += matrix[i, j];
        }

        Console.WriteLine("Addtion of the right diagonal is : {0}", sum);



    }
}





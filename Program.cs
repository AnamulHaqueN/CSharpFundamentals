using System;

class Program
{
    static void Main(string[] args)
    {
        int [][]a = new int[10][];
        for(int i = 0; i < a.Length; i++)
        {
            a[i] = new int[i + 1];
        }

        for(int i = 0; i < a.Length; i++)
        {
            for(int j = 0; j < a[i].Length; j++)
            {
                a[i][j] = i + j;
            }
        }

        for(int i = 0; i < a.Length; i++)
        {
            for(int j = 0; j < a[i].Length; j++)
            {
                Console.Write(a[i][j] + " ");
            }
            Console.WriteLine();
        }
    }
}
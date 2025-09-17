using System;

public class Array : IOutput
{
    private int[] data;

    public Array(int[] initialData)
    {
        this.data = initialData;
    }

    public void ShowEven()
    {
        Console.Write("Even values: ");
        foreach (int item in data)
        {
            if (item % 2 == 0)
            {
                Console.Write($"{item} ");
            }
        }
        Console.WriteLine();
    }

    public void ShowOdd()
    {
        Console.Write("Odd values: ");
        foreach (int item in data)
        {
            if (item % 2 != 0)
            {
                Console.Write($"{item} ");
            }
        }
        Console.WriteLine();
    }
}

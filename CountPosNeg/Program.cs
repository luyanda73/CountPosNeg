using System;

class Program
{
    static void Main()
    {
        // 1. Store 8 numbers in an array
        int[] numbers = { 12, -7, 5, -22, 0, 14, -3, 8 };

        int positiveCount = 0;
        int negativeCount = 0;

        // 2. Use a loop to traverse
        foreach (int num in numbers)
        {
            // 3. Use if condition to count
            if (num > 0)
            {
                positiveCount++;
            }
            else if (num < 0)
            {
                negativeCount++;
            }
        }

        Console.WriteLine($"Positive Numbers: {positiveCount}");
        Console.WriteLine($"Negative Numbers: {negativeCount}");
    }
}
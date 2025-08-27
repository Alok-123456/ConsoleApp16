
using System;

class Program
{
    static void Main()
    {
        float[] scores = { 85.5f, 90.3f, 78.4f, 88.9f, 92.1f };
        float averageScore = CalculateAverageScore(scores);
        Console.WriteLine("Average score: " + averageScore);
    }

    static float CalculateAverageScore(float[] scores)
    {
        float sum = 0;
        foreach (float score in scores)
        {
            sum += score;
        }
        return sum / scores.Length;
    }
}

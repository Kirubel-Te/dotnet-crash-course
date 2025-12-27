namespace Program;

public class Maxim()
{
    public static void ReadData(int[] a)
    {
        for(var i = 0; i < a.Length; i++)
        {
            System.Console.WriteLine("Enter element " + (i + 1) + ": ");
            int.TryParse(System.Console.ReadLine(), out a[i]);
        }
    }
    public static int FindMax(int[] a)
    {
        int max = a[0];
        for(var i = 1; i < a.Length; i++)
        {
            if(a[i] > max)
            {
                max = a[i];
            }
        }
        return max;
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        int[] numbers = new int[5];
        Maxim.ReadData(numbers);
        int max = Maxim.FindMax(numbers);
        System.Console.WriteLine("The maximum value is: " + max);
    }
}
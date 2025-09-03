namespace ConsoleApp1.basics;

public class Problem1
{
    public static KeyValuePair<int, int> show(int [] arr)
    {
        return new(arr.Max(), arr.Min());
    }

    public static int sum(int[] arr)
    {
        return arr.Sum();
    }

    public static Dictionary<string, int> CountOddEven(ref int [] arr)
    {
        int countOdd = arr.Count((e) => e % 2 != 0);
        int  countEven = arr.Count((e) => e % 2 == 0);
        return new Dictionary<string, int>()
        {
            {"countOdd",countOdd},
            {"countEven", countEven}
        };
    }

    public static int SecondHighestNumber(int[] arr)
    {
        int highest = int.MinValue;
        int secondHighest = int.MinValue;
        for (int i = 0; i < arr.Length; i++)
        {
           

            if (arr[i] > highest)
            {
                secondHighest = highest;
                highest = arr[i];
            }
            
        }
        return secondHighest;
    }

    public static int[] RemoveDuplicates(int[] arr)
    {
        return new HashSet<int>(arr).ToArray();
    }
}
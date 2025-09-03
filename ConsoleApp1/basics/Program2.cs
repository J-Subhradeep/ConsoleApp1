namespace ConsoleApp1.basics;

public class Program2
{
    public static int MissingNumber(int[] arr, int n)
    {
        return n * (n + 1) / 2 - arr.Sum();
    }

    public static int[] Duplicates(int[] arr)
    {
        Dictionary<int, int> result = new Dictionary<int, int>();
        foreach (var item in arr)
        {
            if (result.ContainsKey(item))
            {
                result[item]++;
            }
            else
            {
                result.TryAdd(item, 1);
            }

        }

  

        return result.Where((kvp) => kvp.Value > 1).ToDictionary().Keys.ToArray();
    }
}
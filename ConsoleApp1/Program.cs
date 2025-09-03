// See https://aka.ms/new-console-template for more information

using ConsoleApp1.basics;

class Program
{
    public static void Main(string[] args)
    {
        int [] arr = {1,3,12,3,4,14,5 };
        Console.WriteLine(Problem1.show(arr));
        Console.WriteLine(Problem1.sum(arr));

        var countOddEven = Problem1.CountOddEven(ref arr);
        foreach (var keyValuePair in countOddEven)
        {
            Console.WriteLine($"Key {keyValuePair.Key} Value {keyValuePair.Value}");
        }
        Console.WriteLine(Problem1.SecondHighestNumber(arr));

        // foreach (var item in Problem1.RemoveDuplicates(arr))
        // {
        //     Console.Write(item+",");
        // }
        // Console.WriteLine(Program2.MissingNumber([1,2,3,5,6,7,8],8));
        foreach (var duplicate in Program2.Duplicates(arr))
        {
            Console.WriteLine(duplicate);
        }
    }
}
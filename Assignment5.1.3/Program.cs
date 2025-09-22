/*Given an integer array nums, return true if any value appears at least twice in 
 * the array, and return false if every element is distinct.
Example 1:
Input: nums = [1,2,3,1]
Output: true
Example 2:
Input: nums = [1,2,3,4]
Output: false
Example 3:
Input: nums = [1,1,1,3,3,4,3,2,4,2]
Output: true
*/

class Program
{
    public static bool DuplicateInt(int[] numbers)
    {
        for (int i = 0; i < numbers.Length; i++)
        {
            for (int j = i + 1; j < numbers.Length; j++)
            {
                if (numbers[j] == numbers[i])
                { return true; }

            }
        }
        return false;
    }

    public static bool IntAppearsAtLeastTwice(int[] numbers)
    {
        HashSet<int> result = new HashSet<int>();

        foreach (int number in numbers)
        {
            if (result.Contains(number))
                return true;
            result.Add(number);
        }

        return false;

    }

    static void Main(string[] args)
    {
        //Console.WriteLine("Input an array of integers: ");

        int[] nums1 = { 1, 2, 3, 1 };

        Console.WriteLine(DuplicateInt(nums1));

        Console.WriteLine(IntAppearsAtLeastTwice(nums1));

    }
}
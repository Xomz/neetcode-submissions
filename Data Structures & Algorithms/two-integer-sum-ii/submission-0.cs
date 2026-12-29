public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        var pointerOne = 0;
        var pointerTwo = numbers.Length - 1;

        while (pointerOne < pointerTwo)
        {
            if (numbers[pointerOne] + numbers[pointerTwo] > target)
            {
                pointerTwo--;
            }

            if (numbers[pointerOne] + numbers[pointerTwo] < target)
            {
                pointerOne++;
            }

            if (numbers[pointerOne] + numbers[pointerTwo] == target)
            {
                return new int[] {pointerOne + 1, pointerTwo + 1};
            }
        }

        Console.WriteLine("FUCK");
        return new int[2];
    }
}

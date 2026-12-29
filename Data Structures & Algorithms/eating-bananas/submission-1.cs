public class Solution {
    public int MinEatingSpeed(int[] piles, int h) {
        // Find maxVal (O(n))
        var maxVal = 0; 
        foreach(var pile in piles)
        {
            if (pile > maxVal)
            {
                maxVal = pile;
            }
        }

        // Binary search (0, maxVal] until one works
        var i = 1;
        var j = maxVal;
        var minK = j;
        while (i <= j)
        {
            var guessNum = (j + i) / 2;
            var hoursSpent = GetHoursSpentEating(piles, guessNum);

            if (hoursSpent > h) // number too small
            {
                i = guessNum + 1;
            }
            else if (hoursSpent <= h)
            {
                // number just right or too big
                if (guessNum < minK)
                {
                    minK = guessNum;
                }
                j = guessNum - 1;
            }
        }

        return minK;
    }

    // returns hours spent eating (O(n))
    private int GetHoursSpentEating(int[] piles, int k)
    {
        var totalHours = 0;
        for (int i = 0; i < piles.Length; i++)
        {
            var hoursForPile = (double)piles[i] / k; // make sure this conversion works
            totalHours += (int) Math.Ceiling(hoursForPile);
        }
        
        return totalHours;
    }
}

public class Solution {
    public int MaxArea(int[] heights) {
        var maxArea = 0;
        var i = 0;
        var j = heights.Length - 1;

        while (i < j)
        {
            var bucketLength = j - i;

            var area = bucketLength * Math.Min(heights[i], heights[j]);
            if (heights[i] < heights[j])
            {
                i++;
            }
            else if (heights[i] > heights[j])
            {
                j--;
            }
            else
            {
                i++;
            }

            maxArea = Math.Max(area, maxArea);
        }

        return maxArea;
    }
}

public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        // find row
        var mi = 0;
        var mj = matrix.Length - 1;

        while ((mj - mi) > 1)
        {
            var mCheck = (mi + mj) / 2;
            if (matrix[mCheck][0] < target)
            {
                mi = mCheck;
            }
            else if (matrix[mCheck][0] > target)
            {
                mj = mCheck;
            }
            else 
            {
                return true;
            }
        }

        int mInd;
        if (target > matrix[mj][0])
        {
            mInd = mj;
        }
        else if (target < matrix[mj][0])
        {
            mInd = mi;
        }
        else
        {
            return true;
        }

        var ni = 0;
        var nj = matrix[mInd].Length - 1;

        while (ni <= nj)
        {
            var nCheck = (ni + nj) / 2;
            if (target > matrix[mInd][nCheck])
            {
                ni = nCheck + 1;
            }
            else if (target < matrix[mInd][nCheck])
            {
                nj = nCheck - 1;
            }
            else
            {
                return true;
            }
        }

        return false;
    }
}

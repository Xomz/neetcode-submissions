public class Solution {
    
    private List<List<int>> _OutputList;

    private int[] _Nums;

    private int _Target;
    
    public List<List<int>> CombinationSum(int[] nums, int target) {
        _OutputList = new List<List<int>>();    
        _Nums = nums;
        _Target = target;

        Helper(0, new List<int>(), 0);

        return _OutputList;
    }

    public void Helper(int i, List<int> currentCombination, int currSum)
    {
        if (i > _Nums.Length - 1)
        {
            return;
        }
        if (currSum > _Target)
        {
            return;
        }
        if (currSum == _Target)
        {
            Console.Write($"We're cooking. currSum = {currSum} ");
            
            Console.Write("[");
            foreach(var num in currentCombination)
            {
                Console.Write($"{num},");
            }
            Console.Write("]\n");

            _OutputList.Add(currentCombination.ToList());
        }

         // Include Nums[i]
        currentCombination.Add(_Nums[i]);
        Helper(i, currentCombination, currSum + _Nums[i]);

        // Do not include Nums[i]
        currentCombination.RemoveAt(currentCombination.Count - 1);

        for(int j = i + 1; j < _Nums.Length; j++)
        {
            // include all other unprocessed numbers
            currentCombination.Add(_Nums[j]);
            Helper(j, currentCombination, currSum + _Nums[j]);

            // do not
            currentCombination.RemoveAt(currentCombination.Count - 1);
        }
    }
}

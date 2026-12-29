public class Solution {
    public int CarFleet(int target, int[] position, int[] speed) {
        Array.Sort(position, speed);
        Array.Reverse(position);
        Array.Reverse(speed);

        // foreach(var s in speed)
        // {
        //     Console.Write($"{s},");
        // }
        // Console.WriteLine();
        
        // foreach(var p in position)
        // {
        //     Console.Write($"{p},");
        // }
        // Console.WriteLine();

        var stack = new Stack<int>();
        stack.Push(0);
        for (int i = 1; i < position.Length; i++)
        {
            var eta = (double)(target - position[i]) / speed[i];
            var fastestCohort = stack.Peek();
            var cohortEta = (double)(target - position[fastestCohort]) / speed[fastestCohort]; 

            if (eta > cohortEta)
            {
                stack.Push(i);
            }
        }

        return stack.Count;
    }
}

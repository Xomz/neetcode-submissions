public class Solution {
    public int FindJudge(int n, int[][] trust) {
        if (n == 1) return 1;

        var trustDict = new Dictionary<int, HashSet<int>>();
        var trustedByDict = new Dictionary<int, HashSet<int>>();

        foreach(var trustRelationship in trust)
        {
            var personOne = trustRelationship[0];
            var personTwo = trustRelationship[1];

            if (personOne == personTwo)
            {
                continue;
            }

            if (!trustDict.ContainsKey(personOne))
            {
                trustDict[personOne] = new HashSet<int>();
            }
            
            if (!trustedByDict.ContainsKey(personTwo))
            {
                trustedByDict[personTwo] = new HashSet<int>();
            }

            trustDict[personOne].Add(personTwo);
            trustedByDict[personTwo].Add(personOne);
        }

        var judge = -1;        
        for (int i = 1; i <= n; i++)
        {
            if (!trustDict.ContainsKey(i) 
                && trustedByDict.ContainsKey(i)
                && trustedByDict[i].Count == n - 1)
            {
                if (judge != -1)
                {
                    return -1;
                }

                judge = i;
            }
        }

        return judge;
    }
}
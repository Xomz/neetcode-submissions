public class Solution {
    private Dictionary<char, int> _LetterToAlphabetOrder;

    public bool IsAlienSorted(string[] words, string order) {

        _LetterToAlphabetOrder = new Dictionary<char, int>();
        for(int i  = 0; i < order.Length; i++)
        {
            _LetterToAlphabetOrder[order[i]] = i;
        }

        if (words.Length == 1)
        {
            return true;
        }

        for (int i = 1; i < words.Length; i++)
        {
            var previousWord = words[i - 1];
            var currWord = words[i];

            if (!AreInSortedOrder(previousWord, currWord))
            {
                return false;
            }
        }

        return true;
    }

    private bool AreInSortedOrder(string firstWord, string secondWord)
    {
        var i = 0;
        while (i < Math.Min(firstWord.Length, secondWord.Length))
        {
            var firstWordChar = firstWord[i];
            var secondWordChar = secondWord[i];

            if (firstWordChar != secondWordChar)
            {
                return _LetterToAlphabetOrder[firstWordChar]
                     < _LetterToAlphabetOrder[secondWordChar];
            }

            i++;
        }

        return firstWord.Length < secondWord.Length;
    }
    
}
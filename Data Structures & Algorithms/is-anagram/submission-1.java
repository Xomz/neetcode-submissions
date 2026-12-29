class Solution {
    public boolean isAnagram(String s, String t) {
        if (s.length() != t.length())
        {
            return false;
        }

        char[] stringAsCharArray = s.toCharArray();
        Arrays.sort(stringAsCharArray);
        s = new String(stringAsCharArray);

        stringAsCharArray = t.toCharArray();
        Arrays.sort(stringAsCharArray);
        t = new String(stringAsCharArray);

        return s.equals(t);
    }
}

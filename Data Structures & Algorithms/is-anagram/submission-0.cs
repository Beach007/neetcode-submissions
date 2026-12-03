public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) {
            return false;
        }

        var countS = new Dictionary<char, int>();
        var countT = new Dictionary<char, int>();

        foreach (char c in s) {
            if (countS.TryGetValue(c, out int value)) {
                countS[c] = value + 1;
            }

            else {
                countS.Add(c, 1);
            }
        }

        foreach (var c in t) {
            if (countT.TryGetValue(c, out int value)) {
                countT[c] = value + 1;
            }

            else {
                countT.Add(c, 1);
            }
        }

        foreach (var kvp in countS) {
            if (!countT.TryGetValue(kvp.Key, out int value)) {
                return false;
            }

            if (kvp.Value != value) {
                return false;
            }
        }

        return true;
    }
}

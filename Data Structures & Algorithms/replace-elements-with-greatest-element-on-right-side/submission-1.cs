public class Solution {
    public int[] ReplaceElements(int[] arr) {

        int len = arr.Length;
        int[] ans = new int[len];
        int rightMax = -1;

        for (int i = len -1; i >= 0; i--)
        {
            ans[i] = rightMax;
            rightMax = Math.Max(rightMax, arr[i]);   

        }

        return ans;
        
    }
}
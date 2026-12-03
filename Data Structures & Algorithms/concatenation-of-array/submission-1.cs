public class Solution {
    public int[] GetConcatenation(int[] nums) {

        int n = nums.Length;
        int index = 0;
        int[] ans = new int[n * 2];
        
        foreach (var x in Enumerable.Range(0, 2))
        {
            foreach (var j in nums)
            {
                ans[index] = j;

                index++; 
            }
        }

        return ans;
      
    }
}
public class Solution {
    public int RemoveDuplicates(int[] nums) {

        int n = nums.Length;
        int l = 1;

        for (int r = 1; r < n; r++)
        {
            if (nums[r] != nums[r - 1]) 
            {
                nums[l] = nums[r];
                l++;
            }
        }

        return l;
        
    }
}
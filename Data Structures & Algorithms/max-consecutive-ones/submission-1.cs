public class Solution {
    public int FindMaxConsecutiveOnes(int[] nums) {

        int max = 0;
        int count = 0;

        foreach (var num in nums)
        {
            if (num == 0)
            {
                max = Math.Max(max, count);
                count = 0;
            }

            else
            {
                count++;
                max = Math.Max(max, count);

                
            }
            
        }

        return max;
        
    }
}
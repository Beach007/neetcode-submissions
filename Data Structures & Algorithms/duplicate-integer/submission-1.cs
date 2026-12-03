public class Solution
{
	public bool hasDuplicate(int[] nums)
	{
		HashSet<int> hashSet = new();
		
		for(int n = 0; n < nums.Length; n++)
		{
			
			if (hashSet.Contains(nums[n]))
			{
				return true;
			}
			hashSet.Add(nums[n]);
			
		}
		
		return false;

	}
}
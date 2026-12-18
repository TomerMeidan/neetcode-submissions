public class Solution {
    public int MajorityElement(int[] nums) {
        Dictionary<int, int> dix = new();
        int count = nums.Length / 2;

        for(int i = 0 ; i < nums.Length ; i++){
            if(!dix.ContainsKey(nums[i]))
                dix[nums[i]] = 0;
            dix[nums[i]]++;
        }

        foreach(var item in dix){
            if(item.Value > count)
                return item.Key;
        }

        throw new ArgumentException();
    }
}
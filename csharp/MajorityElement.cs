public class MajorityElement {
    public int FindMajority(int[] nums) {
        int count = 0, candidate = 0;
        foreach (int num in nums) {
            if (count == 0) candidate = num;
            count += (num == candidate) ? 1 : -1;
        }
        return candidate;
    }
}

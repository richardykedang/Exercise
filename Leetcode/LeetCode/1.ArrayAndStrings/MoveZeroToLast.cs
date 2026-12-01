namespace LeetCode._1.ArrayAndStrings
{
    public class MoveZeroToLast
    {
        public int[] MoveZeroes(int[] nums)
        {
            int insertPos = 0;

            // Pindahkan semua angka non-zero ke depan
            foreach (int num in nums)
            {
                if (num != 0)
                {
                    nums[insertPos++] = num;
                }
            }

            // Isi sisa dengan 0
            while (insertPos < nums.Length)
            {
                nums[insertPos++] = 0;
            }

            return nums;
        }
    }
}

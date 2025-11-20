using System;

namespace kiemthuphanmem
{
    public class Class1
    {
        // Hàm kiểm tra số nguyên tố
        // Input: n (số nguyên)
        // Output: True (là số NT) hoặc False (không phải số NT)
        public bool KiemTraNguyenTo(int n)
        {
            // 1. Số nhỏ hơn 2 không phải là số nguyên tố
            if (n < 2)
            {
                return false;
            }

            // 2. Kiểm tra các ước từ 2 đến căn bậc 2 của n
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                {
                    return false; // Chia hết cho số khác -> Không phải SNT
                }
            }

            // 3. Nếu không chia hết cho ai -> Là số nguyên tố
            return true;
        }
    }
}
using Microsoft.VisualStudio.TestTools.UnitTesting;
using kiemthuphanmem; // Gọi namespace của project chính

namespace kiemthuphanmem.Tests
{
    [TestClass]
    public class UnitTest1
    {
        // Khởi tạo class cần test
        private Class1 _phanMem = new Class1();

        // --- TEST CASE 1: CÁC SỐ KHÔNG PHẢI NGUYÊN TỐ (Kết quả mong đợi: FALSE) ---
        [TestMethod]
        [DataRow(-5)] // Số âm
        [DataRow(0)]  // Số 0
        [DataRow(1)]  // Số 1 (Biên)
        [DataRow(4)]  // Số chẵn
        [DataRow(9)]  // Số lẻ chia hết cho 3
        public void Test_KhongPhaiSoNguyenTo(int n)
        {
            // Act: Chạy hàm
            bool ketqua = _phanMem.KiemTraNguyenTo(n);

            // Assert: So sánh kết quả
            Assert.IsFalse(ketqua, $"Lỗi: Số {n} lẽ ra KHÔNG phải là số nguyên tố.");
        }

        // --- TEST CASE 2: CÁC SỐ LÀ SỐ NGUYÊN TỐ (Kết quả mong đợi: TRUE) ---
        [TestMethod]
        [DataRow(2)]  // Số nguyên tố chẵn duy nhất
        [DataRow(3)]
        [DataRow(5)]
        [DataRow(11)]
        [DataRow(97)] // Số lớn hơn
        public void Test_LaSoNguyenTo(int n)
        {
            // Act
            bool ketqua = _phanMem.KiemTraNguyenTo(n);

            // Assert
            Assert.IsTrue(ketqua, $"Lỗi: Số {n} lẽ ra PHẢI là số nguyên tố.");
        }
    }
}
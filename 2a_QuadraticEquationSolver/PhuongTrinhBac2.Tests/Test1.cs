using Microsoft.VisualStudio.TestTools.UnitTesting;
using PhuongTrinhBac2.Logic; // Thêm dòng này để sử dụng lớp GiaiPhuongTrinh

namespace PhuongTrinhBac2.Tests
{
    [TestClass]
    public class GiaiPhuongTrinhTests
    {
        /// <summary>
        /// Kiểm tra trường hợp phương trình bậc 2 có 2 nghiệm phân biệt (delta > 0).
        /// </summary>
        [TestMethod]
        public void Giai_DeltaLonHon0_TraVeHaiNghiemPhanBiet()
        {
            // Arrange: Chuẩn bị dữ liệu đầu vào và kết quả mong đợi.
            double a = 1, b = -3, c = 2;
            string expected = "Phương trình có 2 nghiệm phân biệt: x1 = 2 và x2 = 1";

            // Act: Thực thi phương thức cần kiểm tra.
            string actual = GiaiPhuongTrinh.Giai(a, b, c);

            // Assert: So sánh kết quả thực tế với kết quả mong đợi.
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Kiểm tra trường hợp phương trình bậc 2 có nghiệm kép (delta = 0).
        /// </summary>
        [TestMethod]
        public void Giai_DeltaBang0_TraVeNghiemKep()
        {
            // Arrange
            double a = 1, b = -2, c = 1;
            string expected = "Phương trình có nghiệm kép: x1 = x2 = 1";

            // Act
            string actual = GiaiPhuongTrinh.Giai(a, b, c);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Kiểm tra trường hợp phương trình bậc 2 vô nghiệm thực (delta < 0).
        /// </summary>
        [TestMethod]
        public void Giai_DeltaNhoHon0_TraVeVoNghiem()
        {
            // Arrange
            double a = 1, b = 2, c = 3;
            string expected = "Phương trình vô nghiệm thực";

            // Act
            string actual = GiaiPhuongTrinh.Giai(a, b, c);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Kiểm tra trường hợp suy biến thành phương trình bậc nhất (a = 0, b != 0).
        /// </summary>
        [TestMethod]
        public void Giai_AEquals0_TraVeNghiemPhuongTrinhBacNhat()
        {
            // Arrange
            double a = 0, b = 2, c = -4;
            string expected = "Phương trình có một nghiệm duy nhất: x = 2";

            // Act
            string actual = GiaiPhuongTrinh.Giai(a, b, c);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Kiểm tra trường hợp phương trình vô nghiệm (a = 0, b = 0, c != 0).
        /// </summary>
        [TestMethod]
        public void Giai_AAndBEquals0_CNotEquals0_TraVeVoNghiem()
        {
            // Arrange
            double a = 0, b = 0, c = 5;
            string expected = "Phương trình vô nghiệm";

            // Act
            string actual = GiaiPhuongTrinh.Giai(a, b, c);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Kiểm tra trường hợp phương trình có vô số nghiệm (a = 0, b = 0, c = 0).
        /// </summary>
        [TestMethod]
        public void Giai_AllCoefficientsZero_TraVeVoSoNghiem()
        {
            // Arrange
            double a = 0, b = 0, c = 0;
            string expected = "Phương trình có vô số nghiệm";

            // Act
            string actual = GiaiPhuongTrinh.Giai(a, b, c);

            // Assert
            Assert.AreEqual(expected, actual);
        }
    }
}
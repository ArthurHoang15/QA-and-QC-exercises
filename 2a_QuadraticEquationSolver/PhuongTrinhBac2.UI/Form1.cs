using PhuongTrinhBac2.Logic; // Thêm dòng này!

namespace PhuongTrinhBac2.UI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGiai_Click(object sender, EventArgs e)
        {
            double a, b, c;

            // Kiểm tra người dùng nhập có phải là số hay không
            bool isANumber = double.TryParse(txtA.Text, out a);
            bool isBNumber = double.TryParse(txtB.Text, out b);
            bool isCNumber = double.TryParse(txtC.Text, out c);

            if (!isANumber || !isBNumber || !isCNumber)
            {
                MessageBox.Show("Vui lòng nhập các hệ số a, b, c là số hợp lệ!", "Lỗi đầu vào", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Dừng lại nếu nhập sai
            }

            // Gọi hàm Giai từ project Logic
            string ketQua = GiaiPhuongTrinh.Giai(a, b, c);

            // Hiển thị kết quả lên Label
            lblKetQua.Text = "Kết quả: " + ketQua;
        }
    }
}
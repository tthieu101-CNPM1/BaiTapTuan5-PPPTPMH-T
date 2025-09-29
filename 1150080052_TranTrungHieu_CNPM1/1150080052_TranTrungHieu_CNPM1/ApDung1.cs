using System;
using System.Windows.Forms;

namespace _1150080052_TranTrungHieu_CNPM1
{
    public partial class ApDung1 : Form
    {
        public ApDung1()
        {
            InitializeComponent();
        }

        // --- CÁC HÀM TÍNH TOÁN ---

        /// <summary>
        /// Hàm tìm Ước số chung lớn nhất (USCLN) bằng thuật toán Euclid.
        /// </summary>
        private int TimUSCLN(int a, int b)
        {
            // Lấy giá trị tuyệt đối để xử lý số âm
            a = Math.Abs(a);
            b = Math.Abs(b);

            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        /// <summary>
        /// Hàm tìm Bội số chung nhỏ nhất (BSCNN) dựa vào USCLN.
        /// Công thức: BSCNN(a, b) = (|a * b|) / USCLN(a, b)
        /// </summary>
        private int TimBSCNN(int a, int b)
        {
            if (a == 0 || b == 0)
            {
                return 0;
            }
            return Math.Abs(a * b) / TimUSCLN(a, b);
        }

        // --- CÁC SỰ KIỆN CỦA CONTROL ---

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                // Đọc dữ liệu số nguyên từ TextBox
                int soA = Convert.ToInt32(txtSoA.Text.Trim());
                int soB = Convert.ToInt32(txtSoB.Text.Trim());
                int ketQua;

                // Kiểm tra xem RadioButton nào đang được chọn
                if (radUSCLN.Checked)
                {
                    ketQua = TimUSCLN(soA, soB);
                    txtKetQua.Text = ketQua.ToString();
                }
                else if (radBSCNN.Checked)
                {
                    ketQua = TimBSCNN(soA, soB);
                    txtKetQua.Text = ketQua.ToString();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một tùy chọn (USCLN hoặc BSCNN).", "Thông báo");
                }
            }
            catch (FormatException)
            {
                // Bắt lỗi nếu người dùng nhập chữ hoặc để trống
                MessageBox.Show("Vui lòng nhập hai số nguyên hợp lệ!", "Lỗi Dữ Liệu");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Hỏi xác nhận trước khi thoát
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close(); // Đóng Form
            }
        }
    }
}
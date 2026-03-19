using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Service; // Gọi tầng Service

namespace LTMT4_CD232193_NguyenPhucThang_DE07
{
    public partial class FormTimKiem : Form
    {
        // Khai báo Service để lấy dữ liệu tìm kiếm
        private PhongService phongService = new PhongService();

        public FormTimKiem()
        {
            InitializeComponent();
        }

        // Sự kiện click nút Tìm kiếm
        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy từ khóa người dùng nhập (hàm Trim() để xóa khoảng trắng thừa ở 2 đầu)
                string keyword = txtTuKhoa.Text.Trim();

                // Gọi Service tìm kiếm và đổ dữ liệu vào DataTable
                DataTable dtKetQua = phongService.SearchPhongByName(keyword);

                // Hiển thị lên DataGridView
                dgvKetQua.DataSource = dtKetQua;

                // Hiển thị thông báo nếu không tìm thấy (tùy chọn, giúp app xịn hơn)
                if (dtKetQua.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy phòng nào có tên chứa: '" + keyword + "'", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

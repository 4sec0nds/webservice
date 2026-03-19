using Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTMT4_CD232193_NguyenPhucThang_DE07
{
    public partial class FormBaoCao : Form
    {
        private PhongService phongService = new PhongService();
        private LoaiPhongService loaiPhongService = new LoaiPhongService();
        private bool isLoaded = false;

        public FormBaoCao()
        {
            InitializeComponent();
            // Ép form chạy sự kiện Load khi mở lên
            this.Load += FormBaoCao_Load;
        }

        private void FormBaoCao_Load(object sender, EventArgs e)
        {
            try
            {
                // Tải danh sách Loại Phòng vào ComboBox
                DataTable dt = loaiPhongService.GetLoaiPhongAll();
                cboLoaiPhong.DataSource = dt;
                cboLoaiPhong.DisplayMember = "TenLoai";
                cboLoaiPhong.ValueMember = "MaLoai";

                isLoaded = true;

                // Mặc định chọn dòng đầu tiên và chạy báo cáo
                if (cboLoaiPhong.Items.Count > 0)
                {
                    cboLoaiPhong.SelectedIndex = 0;
                    LoadBaoCao();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại phòng: " + ex.Message, "Lỗi");
            }
        }

        private void LoadBaoCao()
        {
            // Chặn lỗi nếu combobox chưa tải xong
            if (!isLoaded || cboLoaiPhong.SelectedValue == null) return;

            try
            {
                int maLoai = 0;
                // Ép kiểu an toàn lấy mã loại
                if (int.TryParse(cboLoaiPhong.SelectedValue.ToString(), out maLoai))
                {
                    DataTable dt = phongService.GetPhongByLoai(maLoai);
                    dgvBaoCao.DataSource = dt;

                    // Cập nhật nhãn đếm tổng số phòng
                    lblTongSo.Text = "Tổng số phòng: " + dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi");
            }
        }

        // Sự kiện khi người dùng chọn Loại Phòng khác thì lập tức đổi danh sách
        private void cboLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBaoCao();
        }

        // Sự kiện nút Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

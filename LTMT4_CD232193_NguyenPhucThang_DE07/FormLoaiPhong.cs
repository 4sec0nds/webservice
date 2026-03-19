using DTO;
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
    public partial class FormLoaiPhong : Form
    {
        private LoaiPhongService service = new LoaiPhongService();

        public FormLoaiPhong()
        {
            InitializeComponent();
        }

        private void FormLoaiPhong_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvLoaiPhong.DataSource = service.GetLoaiPhongAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoaiPhong.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = row.Cells["TenLoai"].Value.ToString();
                txtDongGia.Text = row.Cells["DongGia"].Value.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value.ToString();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            
        }

        
        

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            try
            {
                LoaiPhongDTO lp = new LoaiPhongDTO
                {
                    TenLoai = txtTenLoai.Text,
                    DongGia = string.IsNullOrEmpty(txtDongGia.Text) ? 0 : decimal.Parse(txtDongGia.Text),
                    MoTa = txtMoTa.Text
                };

                service.AddLoaiPhong(lp);
                MessageBox.Show("Thêm thành công!");
                LoadData();
                btnLamMoi.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo");
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaLoai.Text))
                {
                    MessageBox.Show("Vui lòng chọn loại phòng!"); return;
                }

                LoaiPhongDTO lp = new LoaiPhongDTO
                {
                    MaLoai = int.Parse(txtMaLoai.Text),
                    TenLoai = txtTenLoai.Text,
                    DongGia = decimal.Parse(txtDongGia.Text),
                    MoTa = txtMoTa.Text
                };

                service.UpdateLoaiPhong(lp);
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo");
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaLoai.Text)) return;

                if (MessageBox.Show("Xóa loại phòng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    service.DeleteLoaiPhong(int.Parse(txtMaLoai.Text));
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    btnLamMoi.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa");
            }
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtDongGia.Clear();
            txtMoTa.Clear();
            txtTenLoai.Focus();
        }

        private void dgvLoaiPhong_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoaiPhong.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = row.Cells["TenLoai"].Value.ToString();
                txtDongGia.Text = row.Cells["DongGia"].Value.ToString();
                txtMoTa.Text = row.Cells["MoTa"].Value.ToString();
            }
        }

        private void FormLoaiPhong_Load_1(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}

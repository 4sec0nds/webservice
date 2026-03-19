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
    public partial class FormPhong : Form
    {
        private PhongService phongService = new PhongService();
        private LoaiPhongService loaiPhongService = new LoaiPhongService();
        private bool isLoaded = false;

        public FormPhong()
        {
            InitializeComponent();
            this.Load += FormPhong_Load;
        }

        private void FormPhong_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            isLoaded = true;

            if (cboLoaiPhong.Items.Count > 0)
            {
                cboLoaiPhong.SelectedIndex = 0;
                LoadGrid();
            }
        }

        private void LoadComboBox()
        {
            try
            {
                DataTable dt = loaiPhongService.GetLoaiPhongAll();
                cboLoaiPhong.DataSource = dt;
                cboLoaiPhong.DisplayMember = "TenLoai";
                cboLoaiPhong.ValueMember = "MaLoai";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại phòng: " + ex.Message);
            }
        }

        private void LoadGrid()
        {
            if (!isLoaded || cboLoaiPhong.SelectedValue == null) return;

            try
            {
                int maLoai = 0;
                if (int.TryParse(cboLoaiPhong.SelectedValue.ToString(), out maLoai))
                {
                    dgvPhong.DataSource = phongService.GetPhongByLoai(maLoai);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phòng: " + ex.Message);
            }
        }

        private void cboLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhong.Rows[e.RowIndex];
                txtMaPhong.Text = row.Cells["MaPhong"].Value.ToString();
                txtTenPhong.Text = row.Cells["TenPhong"].Value.ToString();
                txtTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaPhong.Clear();
            txtTenPhong.Clear();
            txtTrangThai.Clear();
            txtTenPhong.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int maLoai = 0;
                if (cboLoaiPhong.SelectedValue != null)
                {
                    int.TryParse(cboLoaiPhong.SelectedValue.ToString(), out maLoai);
                }

                PhongDTO p = new PhongDTO
                {
                    TenPhong = txtTenPhong.Text,
                    TrangThai = txtTrangThai.Text,
                    MaLoai = maLoai
                };

                phongService.AddPhong(p);
                MessageBox.Show("Thêm thành công!");
                LoadGrid();
                btnLamMoi.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaPhong.Text)) { MessageBox.Show("Chọn phòng cần sửa!"); return; }

                int maLoai = 0;
                if (cboLoaiPhong.SelectedValue != null)
                {
                    int.TryParse(cboLoaiPhong.SelectedValue.ToString(), out maLoai);
                }

                PhongDTO p = new PhongDTO
                {
                    MaPhong = int.Parse(txtMaPhong.Text),
                    TenPhong = txtTenPhong.Text,
                    TrangThai = txtTrangThai.Text,
                    MaLoai = maLoai
                };

                phongService.UpdatePhong(p);
                MessageBox.Show("Sửa thành công!");
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaPhong.Text)) return;

                if (MessageBox.Show("Xóa phòng này?", "Hỏi", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    int maPhong = int.Parse(txtMaPhong.Text);
                    phongService.DeletePhong(maPhong);
                    MessageBox.Show("Xóa thành công!");
                    LoadGrid();
                    btnLamMoi.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

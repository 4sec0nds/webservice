using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class LoaiPhongDAL
    {
        public DataTable GetAllLoaiPhong()
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM LoaiPhong", conn);
                DataTable dt = new DataTable(); da.Fill(dt); return dt;
            }
        }

        public void InsertLoaiPhong(LoaiPhongDTO lp)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO LoaiPhong (TenLoai, DongGia, MoTa) VALUES (@TL, @DG, @MT)", conn);
                cmd.Parameters.AddWithValue("@TL", lp.TenLoai);
                cmd.Parameters.AddWithValue("@DG", lp.DongGia);
                cmd.Parameters.AddWithValue("@MT", string.IsNullOrEmpty(lp.MoTa) ? (object)System.DBNull.Value : lp.MoTa);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateLoaiPhong(LoaiPhongDTO lp)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE LoaiPhong SET TenLoai=@TL, DongGia=@DG, MoTa=@MT WHERE MaLoai=@ML", conn);
                cmd.Parameters.AddWithValue("@ML", lp.MaLoai);
                cmd.Parameters.AddWithValue("@TL", lp.TenLoai);
                cmd.Parameters.AddWithValue("@DG", lp.DongGia);
                cmd.Parameters.AddWithValue("@MT", string.IsNullOrEmpty(lp.MoTa) ? (object)System.DBNull.Value : lp.MoTa);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteLoaiPhong(int maLoai)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM LoaiPhong WHERE MaLoai=@ML", conn);
                cmd.Parameters.AddWithValue("@ML", maLoai);
                cmd.ExecuteNonQuery();
            }
        }

        // Hàm phụ đếm số phòng để BUS kiểm tra trước khi xóa
        public int CountPhongByLoai(int maLoai)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Phong WHERE MaLoai=@ML", conn);
                cmd.Parameters.AddWithValue("@ML", maLoai);
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
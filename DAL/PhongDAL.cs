using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class PhongDAL
    {
        public DataTable GetPhongByLoai(int maLoai)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Phong WHERE MaLoai = @ML", conn);
                cmd.Parameters.AddWithValue("@ML", maLoai);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable(); da.Fill(dt); return dt;
            }
        }

        public DataTable SearchPhongByName(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Phong WHERE TenPhong LIKE '%' + @KW + '%'", conn);
                cmd.Parameters.AddWithValue("@KW", keyword);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable(); da.Fill(dt); return dt;
            }
        }

        public void InsertPhong(PhongDTO p)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Phong (TenPhong, TrangThai, MaLoai) VALUES (@TP, @TT, @ML)", conn);
                cmd.Parameters.AddWithValue("@TP", p.TenPhong); cmd.Parameters.AddWithValue("@TT", p.TrangThai); cmd.Parameters.AddWithValue("@ML", p.MaLoai);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePhong(PhongDTO p)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Phong SET TenPhong=@TP, TrangThai=@TT, MaLoai=@ML WHERE MaPhong=@MP", conn);
                cmd.Parameters.AddWithValue("@MP", p.MaPhong); cmd.Parameters.AddWithValue("@TP", p.TenPhong);
                cmd.Parameters.AddWithValue("@TT", p.TrangThai); cmd.Parameters.AddWithValue("@ML", p.MaLoai);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeletePhong(int maPhong)
        {
            using (SqlConnection conn = new SqlConnection(DBConnection.ConnectString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Phong WHERE MaPhong=@MP", conn);
                cmd.Parameters.AddWithValue("@MP", maPhong); cmd.ExecuteNonQuery();
            }
        }
    }
}
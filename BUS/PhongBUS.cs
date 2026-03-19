using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class PhongBUS
    {
        private PhongDAL dal = new PhongDAL();

        public DataTable GetPhongByLoai(int maLoai) => dal.GetPhongByLoai(maLoai);
        public DataTable SearchPhongByName(string keyword) => dal.SearchPhongByName(keyword);

        private void KiemTraHopLe(PhongDTO p)
        {
            if (string.IsNullOrWhiteSpace(p.TenPhong)) throw new Exception("Tên phòng không được rỗng!");
            if (string.IsNullOrWhiteSpace(p.TrangThai)) throw new Exception("Trạng thái không được rỗng!");
            if (p.MaLoai <= 0) throw new Exception("Loại phòng không hợp lệ!");
        }

        public void InsertPhong(PhongDTO p) { KiemTraHopLe(p); dal.InsertPhong(p); }
        public void UpdatePhong(PhongDTO p) { KiemTraHopLe(p); dal.UpdatePhong(p); }
        public void DeletePhong(int maPhong) { dal.DeletePhong(maPhong); }
    }
}

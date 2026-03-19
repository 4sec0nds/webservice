using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;
using System.Data;


namespace BUS
{
    public class LoaiPhongBUS
    {
        private LoaiPhongDAL dal = new LoaiPhongDAL();

        public DataTable GetAllLoaiPhong() => dal.GetAllLoaiPhong();

        public void InsertLoaiPhong(LoaiPhongDTO lp)
        {
            if (string.IsNullOrWhiteSpace(lp.TenLoai)) throw new Exception("Tên loại không được rỗng!");
            if (lp.DongGia < 0) throw new Exception("Đơn giá phải >= 0!");
            dal.InsertLoaiPhong(lp);
        }

        public void UpdateLoaiPhong(LoaiPhongDTO lp)
        {
            if (string.IsNullOrWhiteSpace(lp.TenLoai)) throw new Exception("Tên loại không được rỗng!");
            if (lp.DongGia < 0) throw new Exception("Đơn giá phải >= 0!");
            dal.UpdateLoaiPhong(lp);
        }

        public void DeleteLoaiPhong(int maLoai)
        {
            if (dal.CountPhongByLoai(maLoai) > 0)
                throw new Exception("Không thể xóa Loại phòng này vì vẫn còn Phòng liên kết!");
            dal.DeleteLoaiPhong(maLoai);
        }
    }
}
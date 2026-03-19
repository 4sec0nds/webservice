using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class LoaiPhongService
    {
        private LoaiPhongBUS bus = new LoaiPhongBUS();

        public DataTable GetLoaiPhongAll() => bus.GetAllLoaiPhong();
        public void AddLoaiPhong(LoaiPhongDTO lp) => bus.InsertLoaiPhong(lp);
        public void UpdateLoaiPhong(LoaiPhongDTO lp) => bus.UpdateLoaiPhong(lp);
        public void DeleteLoaiPhong(int maLoai) => bus.DeleteLoaiPhong(maLoai);
    }
}

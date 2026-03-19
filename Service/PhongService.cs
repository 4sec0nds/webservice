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
    public class PhongService
    {
        private PhongBUS bus = new PhongBUS();

        public DataTable GetPhongByLoai(int maLoai) => bus.GetPhongByLoai(maLoai);
        public DataTable SearchPhongByName(string keyword) => bus.SearchPhongByName(keyword);
        public void AddPhong(PhongDTO p) => bus.InsertPhong(p);
        public void UpdatePhong(PhongDTO p) => bus.UpdatePhong(p);
        public void DeletePhong(int maPhong) => bus.DeletePhong(maPhong);
    }
}

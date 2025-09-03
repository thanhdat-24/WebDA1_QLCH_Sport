using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CuaHangDoTheThao.Models
{
    public class ViewDonHangDat
    {
        public string TenHoaDon { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal Gia { get; set; }
        public DateTime NgayDat { get; set; }
        public string DiaChi { get; set; }
        public string TenKhachHang { get; set; }
        public int ID_US { get; set; }
        public string SoDienThoai { get; set; }
        public bool TrangThai { get; set; }
        public int TinhTrang { get; set; }
        public string AnhSP { get; set; }
        public string TenPhuongThuc { get; set; }
        public string AnhPhuongThuc { get; set; }
    }
}
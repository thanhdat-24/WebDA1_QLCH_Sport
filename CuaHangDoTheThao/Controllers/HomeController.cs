using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;
using System.Data.Entity;
using PagedList;

namespace CuaHangDoTheThao.Controllers
{
    public class HomeController : Controller
    {
        EASportStoreEntities db = new EASportStoreEntities();
        // GET: Index
        public ActionResult TrangChu(int? page)
        {
            
            if (page == null) page = 1;
            var dsproducts = (from l in db.SanPhams
                              select l).OrderBy(x => x.IDSanPham);
            int pageSize = 24;
            int pageNumber = (page ?? 1);
            // 5. Trả về các Link được phân trang theo kích thước và số trang.
            return View(dsproducts.ToPagedList(pageNumber, pageSize));
        }
        public ActionResult LienHe()
        {
            return View();
        }
        public ActionResult GioiThieu()
        {
            return View();
        }


        public ActionResult TraCuuDonHang(int? id, int? page)
        {
          
            // Kiểm tra session
            if (Session["idUser"] == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            int idUser = (int)Session["idUser"];

            // Truy vấn đơn hàng
            var orders = from dathang in db.DatHangs
                         join DHchitiet in db.ChiTietDatHangs on dathang.IDDatHang equals DHchitiet.idDatHang // 
                         where dathang.idUser == idUser
                         orderby dathang.IDDatHang descending
                         select new ViewDonHangDat()
                         {
                             TenSanPham = (string)DHchitiet.SanPham.TenSanPham,
                             TenHoaDon = (string)dathang.TenDonHang,
                             AnhSP = (string)DHchitiet.SanPham.Anh,
                             SoLuong = (int)DHchitiet.SoLuong,
                             Gia = (decimal)DHchitiet.GiaBan,
                             NgayDat = (DateTime)dathang.Ngaydat,
                             DiaChi = (string)dathang.DiaChi,
                             TinhTrang = (int)dathang.TinhTrangDon,
                             SoDienThoai = (string)dathang.SDT,
                             TenKhachHang = (string)dathang.User.HoTen,
                             ID_US = (int)dathang.idUser,
                             TenPhuongThuc =(string)DHchitiet.PhuongThucThanhToan.TenPhuongThuc,
                             AnhPhuongThuc = (string)DHchitiet.PhuongThucThanhToan.Anh,
                         };

            return View(orders.ToList());
        }
    }
}
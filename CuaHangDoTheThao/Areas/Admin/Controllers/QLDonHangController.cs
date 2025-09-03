using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;

namespace CuaHangDoTheThao.Areas.Admin.Controllers
{
    public class QLDonHangController : Controller
    {
        EASportStoreEntities db = new EASportStoreEntities();
        // GET: Admin/QLDonHang

        public ActionResult DanhSachHD()
        {
            var alldh = db.DatHangs.ToList(); 
            return View(alldh);
        }

        public ActionResult DonHangDaDat(int? id)
        {
            ViewBag.QLDH = "Đơn hàng đã đặt";
            List<ViewDonHangDat> ketqua = new List<ViewDonHangDat>();

            if (id.HasValue)
            {
                var ketquaQuery = from dathang in db.DatHangs
                                  join DHchitiet in db.ChiTietDatHangs on dathang.IDDatHang equals DHchitiet.idDatHang
                                  where dathang.idUser == id
                                  select new ViewDonHangDat()
                                  {
                                      TenSanPham = (string)DHchitiet.SanPham.TenSanPham,
                                      TenHoaDon = (string)dathang.TenDonHang,
                                      SoLuong = (int)DHchitiet.SoLuong,
                                      Gia = (decimal)DHchitiet.GiaBan,
                                      NgayDat = (DateTime)dathang.Ngaydat,
                                      DiaChi = (string)dathang.DiaChi,
                                      TinhTrang = (int)dathang.TinhTrangDon,
                                      SoDienThoai = (string)dathang.User.SoDienThoai,
                                      TenKhachHang = (string)dathang.User.HoTen,
                                      TenPhuongThuc = (string)DHchitiet.PhuongThucThanhToan.TenPhuongThuc,
                                  };

                ketqua = ketquaQuery.ToList();
            }

            if (!ketqua.Any())
            {
                ViewBag.Message = "Chưa có đơn hàng.";
            }

            return View(ketqua);
        }






        public ActionResult DonHangHoanThanh(int id)
        {
            List<ViewDonHangDat> ketqua;

            // Kiểm tra giao chua
            if (db.DatHangs.Any(d => d.idUser == id && d.TinhTrangDon == 1))
            {
                ViewBag.QLDH = "Đơn hàng đã hoàn thành";
                ketqua = (from dathang in db.DatHangs
                          join DHchitiet in db.ChiTietDatHangs on dathang.IDDatHang equals DHchitiet.idDatHang
                          where dathang.idUser == id && dathang.TinhTrangDon == 1
                          select new ViewDonHangDat()
                          {
                             
                              TenSanPham = (string)DHchitiet.SanPham.TenSanPham,
                              TenHoaDon = (string)dathang.TenDonHang,
                              SoLuong = (int)DHchitiet.SoLuong,
                              Gia = (decimal)DHchitiet.GiaBan,
                              NgayDat = (DateTime)dathang.Ngaydat,
                              DiaChi = (string)dathang.DiaChi,
                              TinhTrang = (int)dathang.TinhTrangDon,
                              SoDienThoai = (string)dathang.User.SoDienThoai,
                              TenKhachHang = (string)dathang.User.HoTen,
                          }).ToList();
            }
            else
            {
                ViewBag.QLDH = "Đơn hàng đã đặt";
                //tra về đơn hàng đã đặt
                ketqua = (from dathang in db.DatHangs
                          join DHchitiet in db.ChiTietDatHangs on dathang.IDDatHang equals DHchitiet.idDatHang
                          where dathang.idUser == id
                          select new ViewDonHangDat()
                          {
                              TenSanPham = (string)DHchitiet.SanPham.TenSanPham,
                              TenHoaDon = (string)dathang.TenDonHang,
                              SoLuong = (int)DHchitiet.SoLuong,
                              Gia = (decimal)DHchitiet.GiaBan,
                              NgayDat = (DateTime)dathang.Ngaydat,
                              TinhTrang = (int)dathang.TinhTrangDon,
                          }).ToList();

            }
            return View(ketqua);
        }

        public ActionResult XoaDH(int id)
        {
            var model = db.DatHangs.Find(id);
            if (model != null)
            {
                db.DatHangs.Remove(model);
                db.SaveChanges();
            }
            return RedirectToAction("DanhSachHD");
        }
    }
    }
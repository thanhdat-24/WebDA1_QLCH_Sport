using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;
using PagedList;

namespace CuaHangDoTheThao.Areas.Admin.Controllers
{
    public class QLSanPhamController : Controller
    {
        EASportStoreEntities db = new EASportStoreEntities();
        // GET: Admin/QLSanPham
        public ActionResult QLDSSanPham(int? page,string name, int? IDNCC, int? IDLSP)
        {
            if (page == null) page = 1;
            int pageSize = 8;
            int pageNumber = (page ?? 1);

            IDNCC = IDNCC ?? 0;
            IDLSP = IDLSP ?? 0;
            var ketqua = (from item in db.SanPhams select item).ToList();
            if (!string.IsNullOrEmpty(name))
            {
                ketqua = db.SanPhams.Where(x => x.TenSanPham.Contains(name)).ToList();
            }

            if (IDNCC.HasValue && IDNCC > 0 && IDLSP.HasValue && IDLSP > 0)
            {
                // Lọc sản phẩm theo cả hai IDNCC và IDLSP
                ketqua = ketqua.Where(x => x.idNCC == IDNCC && x.idLoaiSP == IDLSP).ToList();
            }
            else if ((IDNCC.HasValue && IDNCC > 0) || (IDLSP.HasValue && IDLSP > 0))
            {
                // Nếu chỉ có một trong hai IDNCC hoặc IDLSP được cung cấp, lọc sản phẩm dựa trên điều kiện đó
                if (IDNCC.HasValue && IDNCC > 0)
                {
                    ketqua = ketqua.Where(x => x.idNCC == IDNCC).ToList();
                }
                if (IDLSP.HasValue && IDLSP > 0)
                {
                    ketqua = ketqua.Where(x => x.idLoaiSP == IDLSP).ToList();
                }
            }
            ketqua = ketqua.ToList();

            ViewBag.IDNCC = IDNCC;
            ViewBag.IDLSP = IDLSP;
            return View(ketqua.ToPagedList(pageNumber, pageSize));
        }
        public ActionResult ChiTietSanPham(int id)
        {
            // tim doi tuowng id trong database 

            SanPham ketQua = db.SanPhams.Find(id);

            return View(ketQua);
        }
        public ActionResult ThemSP()
        {
            return View(new SanPham());
        }
        [HttpPost]
        public ActionResult ThemSP(SanPham model, HttpPostedFileBase FileAnh)
        {
            var KiemTraTen = db.SanPhams.FirstOrDefault(u => u.TenSanPham == model.TenSanPham);
            if (KiemTraTen != null)
            {
                ModelState.AddModelError("", "Tên Sản Phẩm đã tồn tại. Vui lòng chọn tên khác.");
                return View(model);
            }
            // luu du lieu
            if (string.IsNullOrEmpty(model.TenSanPham) == true)
            {
                ModelState.AddModelError("", "Tên Sản Phẩm Không được trống");
                return View(model);
            }
            if (model.Gia <= 0)
            {
                if (model.SoLuong <= 0)
                {
                    ModelState.AddModelError("", "Số lượng phải lớn hơn 0");
                    return View(model);
                }
                ModelState.AddModelError("", "Giá phải lớn hơn 0");

            }
            if (FileAnh != null && FileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/AnhSanPham/");
                string pathImage = rootFolder + FileAnh.FileName;
                FileAnh.SaveAs(pathImage);
                //Lưu thuộc tính url
                model.Anh = "Data/AnhSanPham/" + FileAnh.FileName;
                db.SanPhams.Add(model);
                db.SaveChanges();
                return RedirectToAction("QLDSSanPham");
            }
            else
            {
                ModelState.AddModelError("", "Không được để trống hình ảnh");
                return View(model);
            }
        }
        public ActionResult CapNhatSP(int id)
        {
            // Tìm Sp cần update
            var sanPhamModel = db.SanPhams.Find(id);
            return View(sanPhamModel);
        }
        [HttpPost]
        public ActionResult CapNhatSP(SanPham model, HttpPostedFileBase FileAnh)
        {
            if (string.IsNullOrEmpty(model.TenSanPham) == true)
            {
                ModelState.AddModelError("", "Tên Sản Phẩm Không được trống");
                return View(model);
            }

            //lưu lại cập nhật SP
            //1.Tìm đối tượng Cần Lưu 
            var updateModel = db.SanPhams.Find(model.IDSanPham);
            //2.Gán Giá Trị cho đối tượng
            updateModel.TenSanPham = model.TenSanPham;
            updateModel.TrangThai = model.TrangThai;
            updateModel.GiaVon = model.GiaVon;
            updateModel.Gia = model.Gia;
            updateModel.GiaKhuyenMai = model.GiaKhuyenMai;
            updateModel.Size = model.Size;
            updateModel.MauSac = model.MauSac;
            updateModel.SoLuong = model.SoLuong;
            updateModel.BaoHanh = model.BaoHanh;
            updateModel.ThongTinSanPham = model.ThongTinSanPham;
            updateModel.idNCC = model.idNCC;
            updateModel.idLoaiSP = model.idLoaiSP;
            updateModel.idHangSanXuat = model.idHangSanXuat;
            if (FileAnh != null && FileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/AnhSanPham/");
                string pathImage = rootFolder + FileAnh.FileName;
                FileAnh.SaveAs(pathImage);
                // Lưu thuộc tính url
                updateModel.Anh = "Data/AnhSanPham/" + FileAnh.FileName;

            }

            var id = db.SaveChanges();
            if (id > 0)
            {
                return RedirectToAction("QLDSSanPham");
            }
            else
            {
                ModelState.AddModelError("", "Không Lưu được Sản Phẩm");
                return View(model);
            }

        }

        public ActionResult XoaSP(int id)
        {
            var model = db.SanPhams.Find(id);
            if (model != null)
            {
                db.SanPhams.Remove(model);
                db.SaveChanges();
            }
            return RedirectToAction("QLDSSanPham");
        }
    }
}
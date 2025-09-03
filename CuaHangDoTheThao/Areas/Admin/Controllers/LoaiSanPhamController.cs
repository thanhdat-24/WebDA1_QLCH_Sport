using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;
namespace CuaHangDoTheThao.Areas.Admin.Controllers
{
    public class LoaiSanPhamController : Controller
    {
        EASportStoreEntities db = new EASportStoreEntities();
        // GET: Admin/LoaiSanPham
        public ActionResult DanhSach(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var ketqua = (from item in db.LoaiSanPhams select item).ToList();
                ketqua = db.LoaiSanPhams.Where(x => x.TenLoaiSP.Contains(name)).ToList();
                return View(ketqua);
            }
            List<LoaiSanPham> danhsachLoaiSanPham = db.LoaiSanPhams.ToList();
            return View(danhsachLoaiSanPham);
        }
        public ActionResult Create()
        {
            return View(new LoaiSanPham());
        }
        [HttpPost]
        public ActionResult Create(LoaiSanPham model)
        {
            var KiemTraTen = db.LoaiSanPhams.FirstOrDefault(u => u.TenLoaiSP == model.TenLoaiSP);
            if (KiemTraTen != null)
            {
                ModelState.AddModelError("", "Tên Loại Sản Phẩm đã tồn tại. Vui lòng chọn tên khác.");
                return View(model);
            }
            if (string.IsNullOrEmpty(model.TenLoaiSP))
            {
                ModelState.AddModelError("", "Tên loại Sản Phẩm Không được trống");
                return View(model);
            }

            db.LoaiSanPhams.Add(model);
            db.SaveChanges();
            return RedirectToAction("DanhSach");
        }
        public ActionResult Edit(int id)
        {
            var TimkiemEdit = db.LoaiSanPhams.Find(id);
            return View(TimkiemEdit);
        }
        [HttpPost]
        public ActionResult Edit(LoaiSanPham model)
        {
            var editLoaiSanPham = db.LoaiSanPhams.Find(model.IDLoaiSP);
            editLoaiSanPham.TenLoaiSP = model.TenLoaiSP;
            editLoaiSanPham.TrangThai = model.TrangThai;
            db.SaveChanges();
            return RedirectToAction("DanhSach");
        }
        public ActionResult Detail(int id)
        {
            var detailLoaiSanPham = db.LoaiSanPhams.Find(id);
            return View(detailLoaiSanPham);
        }
        public ActionResult Delete(int id)
        {
            var deleteLoaiSanPham = db.LoaiSanPhams.Find(id);
            if (deleteLoaiSanPham != null)
            {
                db.LoaiSanPhams.Remove(deleteLoaiSanPham);
                db.SaveChanges();
            }
            return RedirectToAction("DanhSach");
        }
    }
}
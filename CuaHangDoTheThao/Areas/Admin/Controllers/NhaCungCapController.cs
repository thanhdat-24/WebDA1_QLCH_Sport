using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;

namespace CuaHangDoTheThao.Areas.Admin.Controllers
{
    public class NhaCungCapController : Controller
    {
        EASportStoreEntities db = new EASportStoreEntities();
        // GET: Admin/NhaCungCap
        public ActionResult DanhSach(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var ketqua = (from item in db.NhaCungCaps select item).ToList();
                ketqua = db.NhaCungCaps.Where(x => x.TenNhaCungCap.Contains(name)).ToList();
                return View(ketqua);
            }
            List<NhaCungCap> danhsachNhaCungCap = db.NhaCungCaps.ToList();
            return View(danhsachNhaCungCap);

        }
        public ActionResult Create()
        {
            return View(new NhaCungCap());
        }
        [HttpPost]
        public ActionResult Create(NhaCungCap model)
        {
            var KiemTraTen = db.NhaCungCaps.FirstOrDefault(u => u.TenNhaCungCap == model.TenNhaCungCap);
            if (KiemTraTen != null)
            {
                ModelState.AddModelError("", "Tên Nhà Cung Cấp đã tồn tại. Vui lòng chọn tên khác.");
                return View(model);
            }
            if (string.IsNullOrEmpty(model.TenNhaCungCap))
            {
                ModelState.AddModelError("", "Tên Nhà Cung Cấp Không được trống");
                return View(model);
            }

            db.NhaCungCaps.Add(model);
            db.SaveChanges();
            return RedirectToAction("DanhSach");
        }
        public ActionResult Edit(int id)
        {
            var TimkiemEdit = db.NhaCungCaps.Find(id);
            return View(TimkiemEdit);
        }
        [HttpPost]
        public ActionResult Edit(NhaCungCap model)
        {
            var editNhaCungCap = db.NhaCungCaps.Find(model.IDNCC);
            editNhaCungCap.TenNhaCungCap = model.TenNhaCungCap;
            editNhaCungCap.Email = model.Email;
            editNhaCungCap.SoDienThoai = model.SoDienThoai;
            editNhaCungCap.DiaChi = model.DiaChi;
            db.SaveChanges();
            return RedirectToAction("DanhSach");
        }
        public ActionResult Detail(int id)
        {
            var detailNhaCungCap = db.NhaCungCaps.Find(id);
            return View(detailNhaCungCap);
        }
        public ActionResult Delete(int id)
        {
            var deleteNhaCungCap = db.NhaCungCaps.Find(id);
            if (deleteNhaCungCap != null)
            {
                db.NhaCungCaps.Remove(deleteNhaCungCap);
                db.SaveChanges();
            }
            return RedirectToAction("DanhSach");
        }
    }
}
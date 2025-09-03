using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;

namespace CuaHangDoTheThao.Areas.Admin.Controllers
{
    public class HangSanXuatController : Controller
    {
        EASportStoreEntities db = new EASportStoreEntities();
        // GET: Admin/HangSanXuat
        public ActionResult DanhSach(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var ketqua = (from item in db.HangSanXuats select item).ToList();
                ketqua = db.HangSanXuats.Where(x => x.TenHangSanXuat.Contains(name)).ToList();
                return View(ketqua);
            }
            List<HangSanXuat> danhsachHangSanXuat = db.HangSanXuats.ToList();
            return View(danhsachHangSanXuat);
        }
        public ActionResult Create()
        {
            return View(new HangSanXuat());
        }
        [HttpPost]
        public ActionResult Create(HangSanXuat model)
        {
            var KiemTraTen = db.HangSanXuats.FirstOrDefault(u => u.TenHangSanXuat == model.TenHangSanXuat);
            if (KiemTraTen != null)
            {
                ModelState.AddModelError("", "Tên Hãng Sản Xuất đã tồn tại. Vui lòng chọn tên khác.");
                return View(model);
            }
            if (string.IsNullOrEmpty(model.TenHangSanXuat))
            {
                ModelState.AddModelError("", "Tên Hãng Sản Xuất Không được trống");
                return View(model);
            }

            db.HangSanXuats.Add(model);
            db.SaveChanges();
            return RedirectToAction("DanhSach");
        }
        public ActionResult Edit(int id)
        {
            var TimkiemEdit = db.HangSanXuats.Find(id);
            return View(TimkiemEdit);
        }
        [HttpPost]
        public ActionResult Edit(HangSanXuat model)
        {
            var editHangSanXuat = db.HangSanXuats.Find(model.ID);
            editHangSanXuat.TenHangSanXuat = model.TenHangSanXuat;
            db.SaveChanges();
            return RedirectToAction("DanhSach");
        }
        public ActionResult Detail(int id)
        {
            var detailHangSanXuat = db.HangSanXuats.Find(id);
            return View(detailHangSanXuat);
        }
        public ActionResult Delete(int id)
        {
            var deleteHangSanXuat = db.HangSanXuats.Find(id);
            if (deleteHangSanXuat != null)
            {
                db.HangSanXuats.Remove(deleteHangSanXuat);
                db.SaveChanges();
            }
            return RedirectToAction("DanhSach");
        }
    }
}
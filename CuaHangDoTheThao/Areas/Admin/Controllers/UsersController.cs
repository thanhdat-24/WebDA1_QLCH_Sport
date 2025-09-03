using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;
using System.Security.Cryptography;
using System.Text;

namespace CuaHangDoTheThao.Areas.Admin.Controllers
{
    public class UsersController : Controller
    {
        // GET: Admin/QLTaiKhoan
         EASportStoreEntities db = new EASportStoreEntities();
        public ActionResult DangKy()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(User model, HttpPostedFileBase FileAnh)
        {
            var KiemTraTen = db.Users.FirstOrDefault(u => u.TenTaiKhoan == model.TenTaiKhoan);
            if (KiemTraTen != null)
            {
                ModelState.AddModelError("", "Tên tài khoản đã tồn tại. Vui lòng chọn tên khác.");
                return View(model);
            }

            if (string.IsNullOrEmpty(model.TenTaiKhoan) == true)
            {
                ModelState.AddModelError("", "Tên tài khoản Không được trống");
                return View(model);
            }

            if (FileAnh != null && FileAnh.ContentLength > 0)
            {
                //lưu file
                string rootFolder = Server.MapPath("/Data/");
                string pathImage = rootFolder + FileAnh.FileName;
                FileAnh.SaveAs(pathImage);
                //Lưu thuộc tính url
                model.Anh = "Data/" + FileAnh.FileName;

                db.Users.Add(model);
                db.SaveChanges();
                return RedirectToAction("DanhSach");
            }
            else
            {
                ModelState.AddModelError("", "Không được để trống hình ảnh");
                return View(model);
            }
        }

        //create a string MD5(hàm mã hóa pass)
        public static string GetMD5(string str)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] fromData = Encoding.UTF8.GetBytes(str);
            byte[] targetData = md5.ComputeHash(fromData);
            string byte2String = null;

            for (int i = 0; i < targetData.Length; i++)
            {
                byte2String += targetData[i].ToString("x2");

            }
            return byte2String;
        }
        public ActionResult DanhSach(string name)
        {

            if (!string.IsNullOrEmpty(name))
            {
                var ketqua = (from item in db.Users select item).ToList();
                ketqua = db.Users.Where(x => x.TenTaiKhoan.Contains(name)).ToList();
                return View(ketqua);
            }
            List<User> danhsachUser = db.Users.ToList();
            return View(danhsachUser);
        }
        public ActionResult Edit(int id)
        {
            User timkiemUser = db.Users.Find(id);
            return View(timkiemUser);
        }
        [HttpPost]
        public ActionResult Edit(User model, HttpPostedFileBase FileAnh)
        {
            User EditUser = db.Users.Find(model.ID_US);
            EditUser.TenTaiKhoan = model.TenTaiKhoan;
            EditUser.MatKhau = model.MatKhau;
            EditUser.HoTen = model.HoTen;
            EditUser.Email = model.Email;
            EditUser.SoDienThoai = model.SoDienThoai;
            EditUser.DiaChi = model.DiaChi;
            EditUser.idLoaiUsers = model.idLoaiUsers;
            if (FileAnh != null && FileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/Avarta/");
                string pathImage = rootFolder + FileAnh.FileName;
                FileAnh.SaveAs(pathImage);
                // Lưu thuộc tính url
                EditUser.Anh = "Data/Avarta/" + FileAnh.FileName;

            }

            db.SaveChanges();
            return RedirectToAction("DanhSach");
        }
        public ActionResult Detail(int id)
        {
            User detailUser = db.Users.Find(id);
            return View(detailUser);
        }
        public ActionResult Delete(int id)
        {
            //tìm đối tượng xóa
            var deleteUser = db.Users.Find(id);
            //xóa
            if (deleteUser != null)
            {
                db.Users.Remove(deleteUser);
                db.SaveChanges();
            }
            return RedirectToAction("DanhSach");
        }

    }
}
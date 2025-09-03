using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;
using System.Security.Cryptography;
using System.Text;


namespace CuaHangDoTheThao.Controllers
{
    public class TaiKhoanController : Controller
    {
        // GET: TaiKhoan
        EASportStoreEntities db = new EASportStoreEntities();
        
        public ActionResult DangKy()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(User _user)
        {
            //Kiem tra va luu vao db
            if (ModelState.IsValid)
            {
                var check = db.Users.FirstOrDefault(s => s.TenTaiKhoan == _user.TenTaiKhoan);
                var checkemail = db.Users.FirstOrDefault(s => s.Email == _user.Email);
                var checksdt = db.Users.FirstOrDefault(s => s.SoDienThoai == _user.SoDienThoai);
                if (check == null && checkemail == null && checksdt== null )
                {
                    
                    _user.MatKhau = GetMD5(_user.MatKhau);
                    db.Configuration.ValidateOnSaveEnabled = false;
                    db.Users.Add(_user);
                    db.SaveChanges();
                    return RedirectToAction("DangKy_ThanhCong");
                }
                else
                {
                    if(check != null)
                    {
                        ViewBag.error = "* Tên đã tồn tại !";
                    }
                    if(checkemail != null)
                    {
                        ViewBag.erroremail = "* Email đã tồn tại !";
                    }
                    if (checksdt != null)
                    {
                        ViewBag.errorsdt = "* số điện thoại đã đãng ký !";
                    }
                    return View();
                }
            }
            return View();
        }

        //create a string MD5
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

        public ActionResult DangNhap()
        {

            if (Session["idUser"] != null)
            {
                return View("DangNhap_ThanhCong");
            }
            return View("DangNhap");
        }
        [HttpPost]
        public ActionResult DangNhap(string email, string matkhau)
        {
            if (ModelState.IsValid)
            {
                var f_matkhau = GetMD5(matkhau);
                var data = db.Users.Where(s => s.Email.Equals(email) && s.MatKhau.Equals(f_matkhau)).ToList();
                if (data.Count() > 0)
                {
                    Session["NameUser"] = data.FirstOrDefault().TenTaiKhoan;
                    Session["Email"] = data.FirstOrDefault().Email;
                    Session["idUser"] = data.FirstOrDefault().ID_US;
                    return RedirectToAction("DangNhap_ThanhCong");
                }
                else
                {
                    ViewBag.Error = "* Email hoặc mật khẩu không đúng !";
                    return View();
                }
            }
            return View();
        }
        public ActionResult DangXuat()
        {
            Session.Clear();
            return View("DangNhap");
        }
        public ActionResult DangNhap_ThanhCong()
        {
            return View();
        }

        public ActionResult DangKy_ThanhCong()
        {
            return View();
        }

        public ActionResult ThongTinTaiKhoan()
        {
            if (Session["idUser"] == null)
            {
                return RedirectToAction("DangNhap");
            }

            int idUser = (int)Session["idUser"];
            var user = db.Users.Find(idUser);

            if (user == null)
            {
                return HttpNotFound();
            }

            return View(user);
        }


        public ActionResult CapNhat(int id)
        {
            User timkiemUser = db.Users.Find(id);
            return View(timkiemUser);
        }
        [HttpPost]
        public ActionResult CapNhat(User model, HttpPostedFileBase FileAnh)
        {
            User EditUser = db.Users.Find(model.ID_US);
            EditUser.TenTaiKhoan = model.TenTaiKhoan;
            EditUser.MatKhau = model.MatKhau;
            EditUser.HoTen = model.HoTen;
            EditUser.Email = model.Email;
            EditUser.SoDienThoai = model.SoDienThoai;
            EditUser.DiaChi = model.DiaChi;
            if (FileAnh != null && FileAnh.ContentLength > 0)
            {
                string rootFolder = Server.MapPath("/Data/Avarta/");
                string pathImage = rootFolder + FileAnh.FileName;
                FileAnh.SaveAs(pathImage);
                // Lưu thuộc tính url
                EditUser.Anh = "Data/Avarta/" + FileAnh.FileName;

            }

            db.SaveChanges();
            return RedirectToAction("ThongTinTaiKhoan","TaiKhoan");
        }
    }
}
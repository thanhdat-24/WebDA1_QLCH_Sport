using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;
using System.Web.Script.Serialization;
using System.Configuration;
using System.Net.Mail;
using CuaHangDoTheThao.common;


namespace CuaHangDoTheThao.Controllers
{
    public class ShoppingCartController : Controller
    {
        EASportStoreEntities db = new EASportStoreEntities();
        public Cart GetCart()
        {
            Cart cart = Session["Cart"] as Cart;

            if (cart == null || Session["Cart"] == null)
            {
                cart = new Cart();
                Session["Cart"] = cart;
            }
            return cart;
        }
        //Them doi tuong vao giohang
        public ActionResult AddtoCart(int id)
        {
            var sanpham = db.SanPhams.SingleOrDefault(s => s.IDSanPham == id);
            if(sanpham != null)
            {
                GetCart().Add(sanpham);
            }
            return RedirectToAction("ShowGioHang", "ShoppingCart");
        }
        //Hien Thi GO HAng
        public ActionResult ShowGioHang()
        {
            // Kiểm tra nếu giỏ hàng không tồn tại trong Session
            if (Session["Cart"] == null)
            {
                ViewBag.Message = "Giỏ hàng của bạn trống";
                return View();
            }

            // Lấy giỏ hàng từ Session
            Cart cart = Session["Cart"] as Cart;

            // Kiểm tra nếu giỏ hàng trống
            if (cart.Items.Count() == 0)
            {
                ViewBag.Message = "Chưa có sản phẩm trong giỏ hàng.";
            }
            return View(cart);
        }
        public ActionResult CapNhat_SoLuong(FormCollection form)
        {
            Cart cart = Session["Cart"] as Cart;
            int id_sanpham =int.Parse( form["ID_SanPham"]);
            int quantyti = int.Parse(form["Quantyti"]);
            cart.CapNhat_SoLuong(id_sanpham, quantyti);
            return RedirectToAction("ShowGioHang", "ShoppingCart");
        }
        public ActionResult XoaGioHang(int id)
        {
            Cart cart = Session["Cart"] as Cart;
            cart.Xoa_GioHang(id);
            return RedirectToAction("ShowGioHang", "ShoppingCart");
        }
        public PartialViewResult GioHang()
        {
            int total_item = 0;
            Cart cart = Session["Cart"] as Cart;
            if(cart != null)
                total_item = cart.Total_Quantity_in_Cart();
                ViewBag.QuantityCart = total_item;
                return PartialView("GioHang");

        }

        public ActionResult ThanhToanDonHang(string address, string numberphone,string emailship,string shipName)
        {
            if (Session["idUser"] == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }
            else
            {
                //Lay tt tu gio hang tu bien session
                Cart cart = Session["Cart"] as Cart;
                //gan data cho DatHang
                DatHang objDatHang = new DatHang();
                objDatHang.TenDonHang = "DH-" + DateTime.Now.ToString("dd/MM/yyyy/HH:mm");
                objDatHang.idUser = int.Parse(Session["idUser"].ToString());
                objDatHang.Ngaydat = DateTime.Now;
                objDatHang.TinhTrangDon = 1;
                objDatHang.DiaChi = address;
                objDatHang.SDT = numberphone;// lấy địa chỉ từ tham số
                objDatHang.EmailOrder = emailship;
                db.DatHangs.Add(objDatHang);
                //luu tt data vao db
                db.SaveChanges();
                //lay DatHangId vua moi tao luu vao table ChiTietDatHang trong db
                int intDatHangId = objDatHang.IDDatHang;
                List<ChiTietDatHang> lstChiTietDatHang = new List<ChiTietDatHang>();
                foreach (var item in cart.Items)
                {
                    ChiTietDatHang objChiTietDatHang = new ChiTietDatHang();
                    objChiTietDatHang.idDatHang = intDatHangId;
                    objChiTietDatHang.idSanPham = item._giay_shopping.IDSanPham;
                    objChiTietDatHang.GiaBan = item._giay_shopping.GiaKhuyenMai;
                    objChiTietDatHang.SoLuong = item._soluong_shopping;
                    objChiTietDatHang.IdPhuongThucThanhToan = int.Parse(Request.Form["idHTTT"]);


                    db.ChiTietDatHangs.Add(objChiTietDatHang);
                }
                db.ChiTietDatHangs.AddRange(lstChiTietDatHang);
                db.SaveChanges();
                // Gửi email thông tin đơn hàng
                


                string content = System.IO.File.ReadAllText(Server.MapPath("~/content/neworder.html"));
                content = content.Replace("{{CustomerName}}", shipName);
                content = content.Replace("{{Phone}}", numberphone);
                content = content.Replace("{{Email}}", emailship);
                content = content.Replace("{{Address}}", address);
               
                

                    content += "<table>";
                    content += "<thead>";
                    content += "<tr>";
                    content += "<th>Tên sản phẩm</th>";
                    content += "<th style='width: 120px;'>Ảnh sản phẩm</th>";
                    content += "<th>Loại sản phẩm</th>";
                    content += "<th>Bảo hành</th>";
                    content += "<th>Số lượng</th>";
                    content += "<th class='total-price'>Giá tiền</th>";
                    content += "</tr>";
                    content += "</thead>";
                foreach (var item in cart.Items)
                {
                    content += "<tbody>";
                    content += "<tr>";
                    content += "<td style='font-weight:bold;'>" + item._giay_shopping.TenSanPham + "</td>"; // Tên sản phẩm
                    content += "<td><img src='" + item._giay_shopping.Anhlink + "' alt='' style='width: 120px;' /></td>";
                    content += "<td>" + item._giay_shopping.LoaiSanPham.TenLoaiSP + "</td>";
                    content += "<td>" + item._giay_shopping.BaoHanh + " Tháng</td>";
                    content += "<td>" + item._soluong_shopping + "</td>"; // Số lượng
                    content += "<td style='color:red;'>" + string.Format("{0:N0} vnđ", item._giay_shopping.GiaKhuyenMai) + "</td>"; // Giá tiền
                    content += "</tr>";
                    content += "</tbody>";
                    content += "</table>";
                    content += "<p style='color:red;font-weight:bold;''><strong>Tổng giá tiền:</strong> " + string.Format("{0:N0} vnđ", item._giay_shopping.GiaKhuyenMai * item._soluong_shopping) + "</p>"; // Format giá tiền thành chuỗi có dấu phân cách hàng nghìn
                }
                var toEmail = ConfigurationManager.AppSettings["ToEmailAddress"].ToString();
                new MailHelper().SendMail(emailship, "Đơn hàng từ EASport.com.vn", content);
                new MailHelper().SendMail(toEmail, "Đơn hàng từ EASport.com.vn", content);
                cart.ClearCart();
                return RedirectToAction("ThanhToan_ThanhCong", "ShoppingCart");
            }
        }

       



        public ActionResult ThanhToan_ThanhCong()
        {
            
            return View();
        }


    }
}
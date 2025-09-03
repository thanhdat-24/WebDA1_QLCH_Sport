using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CuaHangDoTheThao.Models;
using PagedList;
namespace CuaHangDoTheThao.Controllers
{
    public class SanPhamController : Controller
    {
        EASportStoreEntities db = new EASportStoreEntities();
        // GET: SanPham

        public ActionResult DanhSachSanPham(int? page, string searchTenSP = "", int idHangsx  = 0, int idLoaisp = 0)
        {
            if (page == null) page = 1;
            int pageSize = 18;
            int pageNumber = (page ?? 1);
            if (!string.IsNullOrEmpty(searchTenSP))
           {
                
               var danhsachSP = (from sanPham in db.SanPhams
                                       join HangSX in db.HangSanXuats on sanPham.idHangSanXuat equals HangSX.ID
                                       join LoaiSP in db.LoaiSanPhams on sanPham.idLoaiSP equals LoaiSP.IDLoaiSP
                                       where (sanPham.TenSanPham.ToLower().Contains(searchTenSP.ToLower())) 
                                       & (HangSX.ID == idHangsx || idHangsx == 0) 
                                       & (LoaiSP.IDLoaiSP == idLoaisp || idLoaisp == 0) select sanPham)
                                       .ToList();

                return View(danhsachSP.ToPagedList(pageNumber, pageSize));
            }
            else


            {
                // Nếu không có từ khóa tìm kiếm, trả về tất cả sản phẩm
               
                var SPall = (from sanPham in db.SanPhams
                                            join HangSX in db.HangSanXuats on sanPham.idHangSanXuat equals HangSX.ID
                                            join LoaiSP in db.LoaiSanPhams on sanPham.idLoaiSP equals LoaiSP.IDLoaiSP
                                            where (HangSX.ID == idHangsx || idHangsx == 0)
                                            & (LoaiSP.IDLoaiSP == idLoaisp || idLoaisp == 0)
                                            select sanPham).ToList();


                return View(SPall.ToPagedList(pageNumber, pageSize));
            }
        }

        public ActionResult ChiTietSanPham(int id)
        {
            // Tìm sản phẩm có id tương ứng trong database
            SanPham ketQua = db.SanPhams.Find(id);

            // Tìm các sản phẩm cùng loại
            var sanPhamLienQuan = db.SanPhams.Where(sp => sp.idLoaiSP == ketQua.idLoaiSP && sp.IDSanPham != id).ToList();

            // Truyền cả sản phẩm đang xem và các sản phẩm liên quan đến view
            ViewBag.SanPhamLienQuan = sanPhamLienQuan;
            return View(ketQua);
        }


    }

}
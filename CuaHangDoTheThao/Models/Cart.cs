using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CuaHangDoTheThao.Models
{
    public class CartItem
    {
        public SanPham _giay_shopping { get; set; }
        public int _soluong_shopping { get; set; }
        public ChiTietDatHang _chi_tiet_dat_hang { get; set; }
        public DatHang _dat_hang { get; set; }
    }
    public class Cart
    {
        List<CartItem> items = new List<CartItem>();
        public IEnumerable<CartItem> Items 
        {
            get { return items; }
        }
        public void Add (SanPham _pro, int _quantity = 1)
        {
            var item = items.FirstOrDefault(s => s._giay_shopping.IDSanPham == _pro.IDSanPham);
            if (item == null)
            {
                items.Add(new CartItem
                {
                    _giay_shopping = _pro,
                    _soluong_shopping = _quantity,
                   
                });

            }
            else
            {
                item._soluong_shopping += _quantity;
            }
        }
        public void CapNhat_SoLuong(int id, int _quantity)
        {
            var item = items.Find(s => s._giay_shopping.IDSanPham == id);
            if(item != null)
            {
                item._soluong_shopping = _quantity;
               
            }
        }
        public double TongGiaTien()
        {
            var TongTien = items.Sum(s => s._giay_shopping.GiaKhuyenMai * s._soluong_shopping);
            return (double)TongTien;
        }
        public void Xoa_GioHang(int id)
        {
            items.RemoveAll(s => s._giay_shopping.IDSanPham == id);
        }
        //Tong SL SP trong gio
        public int Total_Quantity_in_Cart()
        {
            return items.Sum(s => s._soluong_shopping);
        }
        public void ClearCart()
        {
            items.Clear();//Xoa gio hang khi thanh toan
        }
    }
}
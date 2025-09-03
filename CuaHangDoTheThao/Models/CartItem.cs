using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace CuaHangDoTheThao.Models
{
    [Serializable]
    public class CartItem1
    {
        
            public SanPham product { set; get; }
            public int Quantity { set; get; }
      
    }
}
using System.Web.Mvc;

namespace CuaHangDoTheThao.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Admin";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Admin_default",
                "Admin/{controller}/{action}/{id}",
                new {Controller ="QLSanPham" , action = "QLDSSanPham", id = UrlParameter.Optional }
            );
        }
    }
}
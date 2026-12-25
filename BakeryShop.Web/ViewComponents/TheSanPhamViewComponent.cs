using BakeryShop.Web.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BakeryShop.Web.ViewComponents;

public class TheSanPhamViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(SanPhamDto sanPham)
    {
        return View(sanPham);
    }
}

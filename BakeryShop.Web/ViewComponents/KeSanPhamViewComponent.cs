using BakeryShop.Web.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace BakeryShop.Web.ViewComponents;

public class KeSanPhamViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(KeSanPhamViewModel duLieuKe)
    {
        return View(duLieuKe);
    }
}

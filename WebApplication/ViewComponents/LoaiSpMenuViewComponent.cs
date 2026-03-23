using Microsoft.AspNetCore.Mvc;
using WebApplication.Repository;


namespace WebApplication.ViewComponents
{
    public class LoaiSpMenuViewComponent : ViewComponent
    {
        private readonly ILoaiSpRepository _loaiSp;

        public LoaiSpMenuViewComponent(ILoaiSpRepository loaiSpRepository)
        {
            _loaiSp = loaiSpRepository;
        }

        public IViewComponentResult Invoke()
        {
            var lstLoaiSp = _loaiSp.GetAllLoaiSps().OrderBy(x => x.Loai);
            return View(lstLoaiSp);
        }
    }
}
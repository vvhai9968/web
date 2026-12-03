using WebBanVaLi.Models;

namespace WebBanVaLi.ViewModels
{
    public class HomeProductDetailViewModel
    {
        public TDanhMucSp danhMucSp { get; set; } = null!;
        public List<TAnhSp> anhSps { get; set; } = new List<TAnhSp>();
    }
}

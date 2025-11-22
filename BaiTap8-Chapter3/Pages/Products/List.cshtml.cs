using BaiTap8_Chapter3.Data;
using BaiTap8_Chapter3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BaiTap8_Chapter3.Pages.Products
{
    public class ListModel : PageModel
    {
        public List<Product> Products { get; set; }
        public void OnGet()
        {
            Products = ProductData.Products; // Load danh sách sản phẩm từ  ProductData
        }
    }
}

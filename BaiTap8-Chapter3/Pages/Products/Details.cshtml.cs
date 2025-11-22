using BaiTap8_Chapter3.Data;
using BaiTap8_Chapter3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BaiTap8_Chapter3.Pages.Products
{
    public class DetailsModel : PageModel
    {
        public Product Product { get; set; }
public IActionResult OnGet(int id)
        {
            Product = ProductData.Products.FirstOrDefault(p => p.Id == id);
            if (Product == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}

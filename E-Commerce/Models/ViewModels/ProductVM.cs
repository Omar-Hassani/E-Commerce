using E_Commerce.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_Commerce.Models.ViewModels
{
    public class ProductVM
    {
        // 1. كائن المنتج الأساسي
        public Product Product { get; set; } = new Product();
       

        [ValidateNever]
        public IEnumerable<SelectListItem>? CategoryList { get; set; }
    }
}
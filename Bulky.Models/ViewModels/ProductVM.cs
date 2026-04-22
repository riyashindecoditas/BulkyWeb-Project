using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bulky.Models.ViewModels
{
    public class ProductVM
    {
        public object Product;

        public Products Products  { get; set; }
        [ValidateNever]
        public IEnumerable<SelectListItem>CategoryList{  get; set; }
    }
}

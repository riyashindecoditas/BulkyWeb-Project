using Bulky.DataAccess;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Bulky.Models.DTOs;
using Bulky.Models.ViewModels;
using Bulky.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Products = Bulky.Models.Products;

namespace BulkyWeb.Areas.Admin
{
    [Area("Admin")]
   // [Authorize(Roles = SD.Role_Admin)]
    public class ProductsController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        private readonly IWebHostEnvironment _webHostEnvironment;   

        public ProductsController(IUnitofWork unitofWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitofWork = unitofWork;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            List<Products> objProductsList = _unitofWork.Products.GetAll(includeProperties: "Category").ToList();
            return View(objProductsList);
        }
        public IActionResult Upsert(int? id)
        {


            ProductVM productVM = new()
            {
                CategoryList = _unitofWork.Category.GetAll().Select(u => new SelectListItem
                {
                    Text = u.Name,
                    Value = u.Id.ToString()
                }),

                Products = new Products()
            };

            if(id==null ||id==0)
            {
                //create
                return View(productVM);
            }
            else
            {
                //update
                productVM.Products = _unitofWork.Products.Get(u => u.Id == id);
                return View(productVM);
            }
        }


        [HttpPost]
        public IActionResult Upsert(ProductVM productVM,IFormFile? file)
        {
          
            /* if (obj.Name.ToLower() == "test" && obj.Name!=null)
             {
                 ModelState.AddModelError("", "Name cann't be test");
             }*/

            if (ModelState.IsValid)
            {
                string wwwRootPath =_webHostEnvironment.WebRootPath;
                if (file != null)
                {
                    string filename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string productpath = Path.Combine(wwwRootPath, "images","product");

                    if (!string.IsNullOrEmpty(productVM.Products.ImageURL))
                    {
                        var OldImagepath = Path.Combine(wwwRootPath,productVM.Products.ImageURL.TrimStart('\\'));


                        if (System.IO.File.Exists(OldImagepath))
                        {
                            System.IO.File.Delete(OldImagepath);
                        }
                    }


                    using (var filestream = new FileStream(Path.Combine(productpath, filename), FileMode.Create))
                    {

                        file.CopyTo(filestream);
                    }

                    productVM.Products.ImageURL = "/images/product/"+ filename;

                }
                if (productVM.Products.Id == 0)
                {
                    _unitofWork.Products.Add(productVM.Products);   // Create
                }
                else
                {
                    _unitofWork.Products.Update(productVM.Products); // Update
                }
                _unitofWork.Save();
               
                TempData["Success"] = "Products created sucessfully ";
                return RedirectToAction("Index");

            }
            return View(productVM);
        }
        public IActionResult Edit(int? id)
        {

            if (id == null || id == 0)
            {
                return NotFound();
            }
            Products? productsobj = _unitofWork.Products.Get(u=>u.Id==id);

            if (productsobj == null)
            {
                return NotFound();
            }
            return View(productsobj);
        }


        [HttpPost]
        public IActionResult Edit(Products obj)
        {

            if (ModelState.IsValid)
            {
                _unitofWork.Products.Update(obj);
                    _unitofWork.Save();
                
                TempData["Success"] = "Products updated sucessfully ";

                return RedirectToAction("Index", "Products");

            }
            return View();
        }

        

        #region API CALLS

        [HttpGet]
        public IActionResult GetAll()
         {

            List<Products> objProductsList = _unitofWork.Products.GetAll(includeProperties: "Category").ToList();
            var productDTO = new List<ProductDTO>();
            foreach (var item in objProductsList)
            {
                productDTO.Add(new ProductDTO
                {
                    Id = item.Id,
                    Title = item.Title,
                    ISBN = item.ISBN,
                    Author = item.Author,
                    ListPrice = item.ListPrice,
                    //Category = item.Category.Name
                });
            }

            // assign this list of products to list of DTOs

            return Json(new { data = productDTO });

            return Json(new {data= objProductsList});
        }
        #endregion

        [HttpDelete]
        public IActionResult Delete(int?id)
        {
            var productToBeDeleted = _unitofWork.Products.Get(u => u.Id == id);
            if(productToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting " });
            }

            var OldImagepath =  Path.Combine(_webHostEnvironment.WebRootPath, productToBeDeleted.ImageURL.TrimStart('\\'));


            if (System.IO.File.Exists(OldImagepath))
            {
                System.IO.File.Delete(OldImagepath);
            }

            _unitofWork.Products.Remove(productToBeDeleted);
            _unitofWork.Save();

            return Json(new { success = true, message = "Deleted Successfully" });
        }

    }
}
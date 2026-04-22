using Bulky.DataAccess;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Bulky.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Category = Bulky.Models.Category;

namespace BulkyWeb.Areas.Admin
{
    [Area("Admin")]
    //[Authorize(Roles = SD.Role_Admin)]
    public class CategoryController : Controller
    {
        private readonly IUnitofWork _unitofWork;
       

        public CategoryController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
        }
        public IActionResult Index()
        {
            List<Category> objCategoryList = _unitofWork.Category.GetAll().ToList();
            return View(objCategoryList);
        }
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Category obj)
        {
            if (obj.Name == obj.DisplayOrder.ToString())
            {
                ModelState.AddModelError("DisplayOrder", "display order shouldn't match name");
            }
            /* if (obj.Name.ToLower() == "test" && obj.Name!=null)
             {
                 ModelState.AddModelError("", "Name cann't be test");
             }*/

            if (ModelState.IsValid)
            {
                _unitofWork.Category.Add(obj);
                _unitofWork.Save();
               
                TempData["Success"] = "Category created sucessfully ";
                return RedirectToAction("Index", "Category");

            }
            return View();
        }
        public IActionResult Edit(int? id)
        {

            if (id == null || id == 0)
            {
                return NotFound();
            }
            Category? categoryobj = _unitofWork.Category.Get(u=>u.Id==id);

            if (categoryobj == null)
            {
                return NotFound();
            }
            return View(categoryobj);
        }


        [HttpPost]
        public IActionResult Edit(Category obj)
        {

            if (ModelState.IsValid)
            {
                _unitofWork.Category.Update(obj);
                    _unitofWork.Save();
                
                TempData["Success"] = "Category updated sucessfully ";

                return RedirectToAction("Index", "Category");

            }
            return View();
        }

        public IActionResult Delete(int? id)
        {

            if (id == null || id == 0)
            {
                return NotFound();
            }
            Category categoryobj = _unitofWork.Category.Get(u => u.Id == id);
            if (categoryobj == null)
            {
                return NotFound();
            }
            return View(categoryobj);
        }


        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? id)
        {
            Category? obj = _unitofWork.Category.Get(u => u.Id == id);
            if (obj == null)
            {
                return NotFound();
            }

            _unitofWork.Category.Remove(obj);
            _unitofWork.Save();
           
            TempData["Success"] = "Category deleted sucessfully ";

            return RedirectToAction("Index", "Category");



        }


    }
}
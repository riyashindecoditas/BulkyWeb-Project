using Bulky.DataAccess;
using Bulky.DataAccess.Repository;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Bulky.Models.DTOs;
using Bulky.Models.ViewModels;
using Bulky.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Companys = Bulky.Models.Company;

namespace BulkyWeb.Areas.Admin
{
    [Area("Admin")]
  //  [Authorize(Roles = SD.Role_Admin)]
    public class CompanyController : Controller
    {
        private readonly IUnitofWork _unitofWork;
        

        public CompanyController(IUnitofWork unitofWork)
        {
            _unitofWork = unitofWork;
           
        }
        public IActionResult Index()
        {
            List<Company> objCompanyList = _unitofWork.Company.GetAll().ToList();
            return View(objCompanyList);
        }
        public IActionResult Upsert(int? id)
        {
            Company company = new();

            if (id == null || id == 0)
            {
                return View(company);
            }
            else
            {
                company = _unitofWork.Company.Get(u => u.Id == id);
                return View(company);
            }
        }


        [HttpPost]
        public IActionResult Upsert(Company companyObj)
        {
          
            /* if (obj.Name.ToLower() == "test" && obj.Name!=null)
             {
                 ModelState.AddModelError("", "Name cann't be test");
             }*/

            if (ModelState.IsValid)
            {
               
               
                if (companyObj.Id == 0)
                {
                    _unitofWork.Company.Add(companyObj);   // Create
                }
                else
                {
                    _unitofWork.Company.Update(companyObj); // Update
                }
                _unitofWork.Save();
               
                TempData["Success"] = "Company created sucessfully ";
                return RedirectToAction("Index");

            }
            return View(companyObj);
        }
        public IActionResult Edit(int? id)
        {

            if (id == null || id == 0)
            {
                return NotFound();
            }
            Companys? companyobj = _unitofWork.Company.Get(u=>u.Id==id);

            if (companyobj == null)
            {
                return NotFound();
            }
            return View(companyobj);
        }


        [HttpPost]
        public IActionResult Edit(Companys obj)
        {

            if (ModelState.IsValid)
            {
                _unitofWork.Company.Update(obj);
                    _unitofWork.Save();
                
                TempData["Success"] = "Company updated sucessfully ";

                return RedirectToAction("Index", "Company");

            }
            return View();
        }



        #region API CALLS

        [HttpGet]
        public IActionResult GetAll()
        {
            var companyList = _unitofWork.Company.GetAll();
            return Json(new { data = companyList });
        }
        #endregion

        [HttpDelete]
        public IActionResult Delete(int?id)
        {
            var companyToBeDeleted = _unitofWork.Company.Get(u => u.Id == id);
            if(companyToBeDeleted == null)
            {
                return Json(new { success = false, message = "Error while deleting " });
            }

            _unitofWork.Company.Remove(companyToBeDeleted);
            _unitofWork.Save();

            return Json(new { success = true, message = "Deleted Successfully" });
        }

    }
}
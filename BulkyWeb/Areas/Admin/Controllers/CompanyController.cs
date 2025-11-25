using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class CompanyController : Controller
    {
        private readonly IUnitOfWork _Unit;
        public CompanyController(IUnitOfWork Unit)
        {
            _Unit = Unit;
        }

        public IActionResult Index()
        {
            List<Company> objList = _Unit.Company.GetAll().ToList();
            return View(objList);
        }

        public IActionResult Upsert(int? id)
        {
            Company company = new Company();
            if (id == null || id == 0)
            {
                // Create
                return View(company);
            }
            else
            {
                // Update
                company = _Unit.Company.Get(u => u.ID == id);
                return View(company);

            }
        }
        [HttpPost]
        public IActionResult Upsert(Company Obj)
        {
            if(ModelState.IsValid)
            {
                if(Obj.ID == 0)
                {
                    //Create
                    _Unit.Company.Add(Obj);
                    TempData["success"] = "Company created successfully";
                }
                else
                {
                    //Update
                    _Unit.Company.Update(Obj);
                    TempData["success"] = "Company updated successfully";
                }
                _Unit.Save();
                return RedirectToAction("Index");
            }
            return View();

        }



        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Company> objList = _Unit.Company.GetAll().ToList();
            return Json(new { data = objList });
        }

        [HttpDelete]
        public IActionResult Delete(int? id)
        {
            var obj = _Unit.Company.Get(u => u.ID == id);
            if (obj == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }
            _Unit.Company.Remove(obj);
            _Unit.Save();
            return Json(new { success = true, message = "Delete Successful" });
        }
        #endregion
    }


}



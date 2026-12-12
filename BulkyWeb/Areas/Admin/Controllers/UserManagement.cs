using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class UserManagement : Controller
    {
        private readonly ApplicationDbContext _Db;
        public UserManagement(ApplicationDbContext Db)
        {
            _Db = Db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ManageUserRole(string Userid)
        {
            var user = _Db.ApplicationUser.FirstOrDefault(u => u.Id == Userid);
            if (user == null)
            {
                return NotFound();
            }

            var rolesUsers = _Db.UserRoles.ToList();
            var roles = _Db.Roles.ToList();

            // Find role id assigned to this user, then the role name
            var roleId = rolesUsers.FirstOrDefault(ur => ur.UserId == Userid)?.RoleId;
            var userRoleName = roles.FirstOrDefault(r => r.Id == roleId)?.Name;

            CompanyVM companyVM = new CompanyVM()
            {
                ApplicationUser = user,
                RoleList = roles.Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Name
                }),
                CompanyList = _Db.Company.Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.ID.ToString()
                })
            };

            companyVM.ApplicationUser.Role = userRoleName;
            return View(companyVM);
        }
        [HttpPost]
        public IActionResult ManageUserRole(CompanyVM companyVM)
        {
            return RedirectToAction(nameof(Index));
        }



        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            List<ApplicationIdentityUser> objList = _Db.ApplicationUser.Include(u => u.Company).ToList();
            var rolesUsers = _Db.UserRoles.ToList();
            var roles = _Db.Roles.ToList();
            foreach (var user in objList)
            {
                var RolesID = rolesUsers.FirstOrDefault(u => u.UserId == user.Id)?.RoleId;
                user.Role = roles.FirstOrDefault(u => u.Id == RolesID)?.Name;
                if (user.Company == null)
                {
                    user.Company = new Company()
                    {
                        Name = ""
                    };
                }
            }
            return Json(new { data = objList });
        }

        [HttpPost]
        public IActionResult LoclUnlock([FromBody]string id)
        {
            var objfromdDb = _Db.ApplicationUser.FirstOrDefault(u => u.Id == id);
            if(objfromdDb == null)
            {
                return Json(new { success = false, message = "Error While trying To Lock/Unlocking" });
            }

            if(objfromdDb.LockoutEnd != null && objfromdDb.LockoutEnd > DateTime.Now)
            {
                //user is currently locked, we will unlock them
                objfromdDb.LockoutEnd = DateTime.Now;
            }
            else
            {
                objfromdDb.LockoutEnd = DateTime.Now.AddYears(100);
            }
            _Db.ApplicationUser.Update(objfromdDb);
            _Db.SaveChanges();
            return Json(new { success = true, message = "Operation Successful" });
        }
        #endregion
    }


}



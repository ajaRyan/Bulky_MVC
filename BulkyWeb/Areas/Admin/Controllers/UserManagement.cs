using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
        private readonly UserManager<IdentityUser> _userManager;
        public UserManagement(ApplicationDbContext Db, UserManager<IdentityUser> userManager)
        {
            _Db = Db;
            _userManager = userManager;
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

            RoleManagementVM RoleManagementVM = new RoleManagementVM()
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

            RoleManagementVM.ApplicationUser.Role = userRoleName;
            return View(RoleManagementVM);
        }
        [HttpPost]
        public IActionResult ManageUserRole(RoleManagementVM ObjVM)
        {
            string RoleID = _Db.UserRoles.FirstOrDefault(r => r.UserId == ObjVM.ApplicationUser.Id).RoleId;
            string OldRole = _Db.Roles.FirstOrDefault(r => r.Id == RoleID).Name;

            if(ObjVM.ApplicationUser.Role != OldRole)
            {
                ApplicationIdentityUser user = _Db.ApplicationUser.FirstOrDefault(u => u.Id == ObjVM.ApplicationUser.Id);
                if (ObjVM.ApplicationUser.Role == SD.Role_Comp)
                {
                    user.CompanyID = ObjVM.ApplicationUser.CompanyID;
                }
                if(OldRole == SD.Role_Comp)
                {
                    user.CompanyID = null;
                }
                ///V2 Assign Role
                //if(ObjVM.ApplicationUser.Role == SD.Role_Comp)
                //{
                //    //Assign Company Role
                //    _Db.UserRoles.RemoveRange(_Db.UserRoles.Where(u => u.UserId == ObjVM.ApplicationUser.Id));
                //    _Db.UserRoles.Add(new Microsoft.AspNetCore.Identity.IdentityUserRole<string>
                //    {
                //        RoleId = _Db.Roles.FirstOrDefault(r => r.Name == SD.Role_Comp).Id,
                //        UserId = ObjVM.ApplicationUser.Id
                //    });
                //    _Db.SaveChanges();
                //}
                //else
                //{
                //    //Assign Other Role
                //    _Db.UserRoles.RemoveRange(_Db.UserRoles.Where(u => u.UserId == ObjVM.ApplicationUser.Id));
                //    _Db.UserRoles.Add(new Microsoft.AspNetCore.Identity.IdentityUserRole<string>
                //    {
                //        RoleId = _Db.Roles.FirstOrDefault(r => r.Name == ObjVM.ApplicationUser.Role).Id,
                //        UserId = ObjVM.ApplicationUser.Id
                //    });
                //    _Db.SaveChanges();
                //}
                //if(ObjVM.ApplicationUser.Role == SD.Role_Comp)
                //{
                //    user.CompanyID = ObjVM.ApplicationUser.CompanyID;
                //}
                _Db.SaveChanges();
                _userManager.RemoveFromRoleAsync(user, OldRole).GetAwaiter().GetResult();
                _userManager.AddToRoleAsync(user, ObjVM.ApplicationUser.Role).GetAwaiter().GetResult();

            }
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



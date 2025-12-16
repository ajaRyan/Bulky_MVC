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
        private readonly IUnitOfWork _unitOfWork;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;
        public UserManagement( UserManager<IdentityUser> userManager, IUnitOfWork unitOfWork, RoleManager<IdentityRole> roleManager)
        {

            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _roleManager = roleManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ManageUserRole(string Userid)
        {
            var user = _unitOfWork.ApplicationUser.Get(u => u.Id == Userid, IncludeProperti: "Company");
            if (user == null)
            {
                return NotFound();
            }

         

            RoleManagementVM RoleManagementVM = new RoleManagementVM()
            {
                ApplicationUser = user,
                RoleList = _roleManager.Roles.Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Name
                }),
                CompanyList = _unitOfWork.Company.GetAll().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.ID.ToString()
                })
            };

            RoleManagementVM.ApplicationUser.Role = _userManager.GetRolesAsync(_unitOfWork.ApplicationUser.Get(u => u.Id == Userid)).GetAwaiter().GetResult().FirstOrDefault();
            return View(RoleManagementVM);
        }
        [HttpPost]
        public IActionResult ManageUserRole(RoleManagementVM ObjVM)
        {
          
            string OldRole = _userManager.GetRolesAsync(_unitOfWork.ApplicationUser.Get(u => u.Id == ObjVM.ApplicationUser.Id)).GetAwaiter().GetResult().FirstOrDefault();
             ApplicationIdentityUser user = _unitOfWork.ApplicationUser.Get(u => u.Id == ObjVM.ApplicationUser.Id, isTracked : true);

            if (ObjVM.ApplicationUser.Role != OldRole)
            {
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
                _unitOfWork.Save();
                _userManager.RemoveFromRoleAsync(user, OldRole).GetAwaiter().GetResult();
                _userManager.AddToRoleAsync(user, ObjVM.ApplicationUser.Role).GetAwaiter().GetResult();

            }
            else
            {
                if (ObjVM.ApplicationUser.Role == SD.Role_Comp && user.CompanyID != ObjVM.ApplicationUser.CompanyID)
                {
                    user.CompanyID = ObjVM.ApplicationUser.CompanyID;
                    _unitOfWork.ApplicationUser.Update(user);
                    _unitOfWork.Save();
                }
            }
                return RedirectToAction(nameof(Index));
        }



        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            List<ApplicationIdentityUser> objList = _unitOfWork.ApplicationUser.GetAll(IncludeProperti: "Company").ToList();
            //var rolesUsers = _Db.UserRoles.ToList();
            //var roles = _roleManager.Roles.ToList();
            foreach (var user in objList)
            {
                //var RolesID = rolesUsers.FirstOrDefault(u => u.UserId == user.Id)?.RoleId;
                //user.Role = roles.FirstOrDefault(u => u.Id == RolesID)?.Name;
                user.Role = _userManager.GetRolesAsync(user).GetAwaiter().GetResult().FirstOrDefault();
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
            var objfromdDb = _unitOfWork.ApplicationUser.Get(u => u.Id == id);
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
            _unitOfWork.ApplicationUser.Update(objfromdDb);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Operation Successful" });
        }
        #endregion
    }


}



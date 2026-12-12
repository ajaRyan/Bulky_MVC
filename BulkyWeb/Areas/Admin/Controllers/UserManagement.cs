using BulkyBook.DataAccess.Data;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class UserManagement : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public UserManagement(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ManageUserRole(string userId)
        {
            var user = _db.ApplicationUser.FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                return NotFound();
            }

            var currentRole = _userManager.GetRolesAsync(user).GetAwaiter().GetResult().FirstOrDefault();
            var companyVM = BuildCompanyVm(user, currentRole);
            return View(companyVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageUserRole(CompanyVM companyVM)
        {
            var user = await _db.ApplicationUser.FirstOrDefaultAsync(u => u.Id == companyVM.ApplicationUser.Id);
            if (user == null)
            {
                return NotFound();
            }

            var selectedRole = companyVM.ApplicationUser.Role;
            if (string.IsNullOrWhiteSpace(selectedRole))
            {
                ModelState.AddModelError("ApplicationUser.Role", "Please select a role.");
                return View(BuildCompanyVm(user, selectedRole));
            }

            if (selectedRole == SD.Role_Comp && companyVM.ApplicationUser.CompanyID.GetValueOrDefault() == 0)
            {
                ModelState.AddModelError("ApplicationUser.CompanyID", "Please select a company for Company role users.");
                return View(BuildCompanyVm(user, selectedRole));
            }

            var existingRoles = await _userManager.GetRolesAsync(user);
            if (existingRoles.Count > 0)
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, existingRoles);
                if (!removeResult.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, "Unable to update existing user roles.");
                    return View(BuildCompanyVm(user, selectedRole));
                }
            }

            var addResult = await _userManager.AddToRoleAsync(user, selectedRole);
            if (!addResult.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Unable to assign selected role.");
                return View(BuildCompanyVm(user, selectedRole));
            }

            user.CompanyID = selectedRole == SD.Role_Comp ? companyVM.ApplicationUser.CompanyID : null;
            await _db.SaveChangesAsync();

            TempData["Success"] = "User role and company updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        private CompanyVM BuildCompanyVm(ApplicationIdentityUser user, string? currentRole)
        {
            var roles = _db.Roles.AsNoTracking().ToList();
            var companies = _db.Company.AsNoTracking().ToList();
            user.Role = currentRole;

            return new CompanyVM
            {
                ApplicationUser = user,
                RoleList = roles.Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Name
                }),
                CompanyList = companies.Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.ID.ToString()
                })
            };
        }

        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            List<ApplicationIdentityUser> objList = _db.ApplicationUser.Include(u => u.Company).AsNoTracking().ToList();
            var rolesUsers = _db.UserRoles.AsNoTracking().ToList();
            var roles = _db.Roles.AsNoTracking().ToList();

            foreach (var user in objList)
            {
                var roleId = rolesUsers.FirstOrDefault(u => u.UserId == user.Id)?.RoleId;
                user.Role = roles.FirstOrDefault(r => r.Id == roleId)?.Name ?? string.Empty;
                user.Company ??= new Company { Name = string.Empty };
            }

            return Json(new { data = objList });
        }

        [HttpPost]
        public IActionResult LockUnlock([FromBody] string id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(currentUserId) && currentUserId == id)
            {
                return Json(new { success = false, message = "You cannot lock your own active admin account." });
            }

            var objFromDb = _db.ApplicationUser.FirstOrDefault(u => u.Id == id);
            if (objFromDb == null)
            {
                return Json(new { success = false, message = "Error while trying to lock or unlock user." });
            }

            if (objFromDb.LockoutEnd != null && objFromDb.LockoutEnd > DateTimeOffset.UtcNow)
            {
                objFromDb.LockoutEnd = DateTimeOffset.UtcNow;
            }
            else
            {
                objFromDb.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
            }

            _db.ApplicationUser.Update(objFromDb);
            _db.SaveChanges();
            return Json(new { success = true, message = "Operation successful." });
        }

        [HttpPost]
        public IActionResult LoclUnlock([FromBody] string id) => LockUnlock(id);
        #endregion
    }
}

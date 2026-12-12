using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.Repository;
using BulkyBook.Models;
using BulkyBook.Models.ViewModels;
using BulkyBook.Utility;
using BulkyWeb.Areas.Admin.Controllers;
using BulkyWeb.Areas.Customer.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using System.Security.Claims;
using System.Text.Json;
using Xunit;

namespace Bulky.Tests;

public sealed class ControllerLogicTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _provider;
    private readonly ApplicationDbContext _db;

    public ControllerLogicTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(_connection));
        services.AddIdentityCore<IdentityUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        _provider = services.BuildServiceProvider();
        _db = _provider.GetRequiredService<ApplicationDbContext>();
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _provider.Dispose();
        _connection.Dispose();
    }

    private static void AttachUserAndSession(Controller controller, string userId, params string[] roles)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId) };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")),
            Session = new InMemorySession()
        };

        controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        controller.TempData = new TempDataDictionary(httpContext, new FakeTempDataProvider());
    }

    [Fact]
    public void HomeController_DetailPost_IncrementsAndPersistsExistingCartItem()
    {
        var user = new ApplicationIdentityUser { Id = "u1", UserName = "u1@test.local", Email = "u1@test.local", FullName = "User One" };
        _db.ApplicationUser.Add(user);
        _db.ShopingCarts.Add(new ShopingCart { ApplicationUserID = "u1", ProductId = 1, Count = 2 });
        _db.SaveChanges();
        _db.ChangeTracker.Clear();

        var controller = new HomeController(NullLogger<HomeController>.Instance, new UnitOfWork(_db));
        AttachUserAndSession(controller, "u1", SD.Roole_Cust);

        var result = controller.Detail(new ShopingCart { ProductId = 1, Count = 3 });
        Assert.IsType<RedirectToActionResult>(result);

        var updated = _db.ShopingCarts.AsNoTracking().Single(c => c.ApplicationUserID == "u1" && c.ProductId == 1);
        Assert.Equal(5, updated.Count);
    }

    [Fact]
    public void CartController_SummaryPost_CreatesOrderAndClearsShoppingCart()
    {
        var user = new ApplicationIdentityUser { Id = "u2", UserName = "u2@test.local", Email = "u2@test.local", FullName = "Buyer", PhoneNumber = "08123", Alamat = "Jl Test", Kota = "Batam", Provinsi = "Kepri", Kodepos = "29400" };
        _db.ApplicationUser.Add(user);
        _db.ShopingCarts.Add(new ShopingCart { ApplicationUserID = "u2", ProductId = 1, Count = 2 });
        _db.SaveChanges();

        var controller = new CartController(new UnitOfWork(_db))
        {
            ShoppingCartVM = new ShoppingCartVM
            {
                OrderHeader = new OrderHeader
                {
                    Name = "Buyer",
                    PhoneNumber = "08123",
                    Alamat = "Jl Test",
                    Kota = "Batam",
                    Provinsi = "Kepri",
                    KodePos = "29400"
                }
            }
        };
        AttachUserAndSession(controller, "u2", SD.Roole_Cust);

        var result = Assert.IsType<RedirectToActionResult>(controller.SummaryPost());
        Assert.Equal(nameof(CartController.OrderConfirmation), result.ActionName);
        Assert.Empty(_db.ShopingCarts.Where(c => c.ApplicationUserID == "u2").ToList());
        Assert.Single(_db.OrderHeaders.Where(o => o.ApplicationUserID == "u2").ToList());
        Assert.Single(_db.OrderDetails.ToList());
    }

    [Fact]
    public async Task UserManagement_PreventsSelfLockout_AndUpdatesRoleAndCompany()
    {
        var userManager = _provider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = _provider.GetRequiredService<RoleManager<IdentityRole>>();

        await roleManager.CreateAsync(new IdentityRole(SD.Role_Admin));
        await roleManager.CreateAsync(new IdentityRole(SD.Role_Comp));

        var admin = new ApplicationIdentityUser { Id = "admin1", UserName = "admin@test.local", Email = "admin@test.local", FullName = "Admin" };
        var target = new ApplicationIdentityUser { Id = "target1", UserName = "target@test.local", Email = "target@test.local", FullName = "Target" };
        await userManager.CreateAsync(admin);
        await userManager.CreateAsync(target);
        await userManager.AddToRoleAsync(admin, SD.Role_Admin);

        var controller = new UserManagement(_db, userManager);
        AttachUserAndSession(controller, "admin1", SD.Role_Admin);

        var selfLock = Assert.IsType<JsonResult>(controller.LockUnlock("admin1"));
        var json = JsonSerializer.Serialize(selfLock.Value);
        Assert.Contains("\"success\":false", json);

        var postResult = await controller.ManageUserRole(new CompanyVM
        {
            ApplicationUser = new ApplicationIdentityUser
            {
                Id = "target1",
                FullName = "Target",
                Role = SD.Role_Comp,
                CompanyID = 1
            },
            RoleList = [],
            CompanyList = []
        });

        Assert.IsType<RedirectToActionResult>(postResult);
        var updatedTarget = await _db.ApplicationUser.AsNoTracking().SingleAsync(u => u.Id == "target1");
        Assert.Equal(1, updatedTarget.CompanyID);
        Assert.True(await userManager.IsInRoleAsync(updatedTarget, SD.Role_Comp));
    }

    [Fact]
    public void OrderController_Invoice_BlocksOtherCustomers()
    {
        var owner = new ApplicationIdentityUser { Id = "owner1", UserName = "owner@test.local", Email = "owner@test.local", FullName = "Owner" };
        _db.ApplicationUser.Add(owner);
        var order = new OrderHeader
        {
            ApplicationUserID = "owner1",
            Name = "Owner",
            PhoneNumber = "08123",
            Alamat = "Jl A",
            Kota = "Batam",
            Provinsi = "Kepri",
            KodePos = "29400",
            OrderTime = DateTime.UtcNow,
            OrderTotal = 40
        };
        _db.OrderHeaders.Add(order);
        _db.SaveChanges();

        var controller = new OrderController(new UnitOfWork(_db));
        AttachUserAndSession(controller, "other-customer", SD.Roole_Cust);

        Assert.IsType<ForbidResult>(controller.Invoice(order.ID));

        AttachUserAndSession(controller, "owner1", SD.Roole_Cust);
        Assert.IsType<ViewResult>(controller.Invoice(order.ID));
    }

    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    private sealed class InMemorySession : ISession
    {
        private readonly Dictionary<string, byte[]> _store = [];
        public IEnumerable<string> Keys => _store.Keys;
        public string Id => "test-session";
        public bool IsAvailable => true;
        public void Clear() => _store.Clear();
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Remove(string key) => _store.Remove(key);
        public void Set(string key, byte[] value) => _store[key] = value;
        public bool TryGetValue(string key, out byte[] value) => _store.TryGetValue(key, out value!);
    }
}

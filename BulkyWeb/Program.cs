using BulkyBook.DataAccess.Data;
using BulkyBook.DataAccess.DbInitializer;
using BulkyBook.DataAccess.Repository;
using BulkyBook.DataAccess.Repository.IRepository;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//menambahkan servic dbcontext, dan source contextnya, kemudian option akan mengantur jenis service server apa yang digunakan dan apa koneksi stringnya
builder.Services.AddDbContext<ApplicationDbContext>(
    option =>
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//Menambahkan service identity, dan menyimpan data identity di database context yang sudah dibuat -> memberitahu program bahwa application db context membantu menggelolah table
//Default identity menggunakan IdentityUser bawaan dari microsoft
//builder.Services.AddDefaultIdentity<IdentityUser>().AddEntityFrameworkStores<ApplicationDbContext>();
//Jika ingin menggunakan role pada identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
//Contoh dari identity menggunakan option -> Harus melakukan konfirmasi akun untuk masuk ke aplikasi
//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicationDbContext>();


//Menambahkan Service Cookie untuk mengatur halaman login, logout, dan access denied
builder.Services.ConfigureApplicationCookie(option =>
{
    option.LoginPath = $"/Identity/Account/Login";
    option.LogoutPath = $"/Identity/Account/Logout";
    option.AccessDeniedPath = $"/Identity/Account/AccessDenied";
});

///Menambahkan Service Session
///Session adalah cara menyimpan data user sementara selama user tersebut mengakses aplikasi web
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
var facebookAppId = builder.Configuration["Authentication:Facebook:AppId"];
var facebookAppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
if (!string.IsNullOrWhiteSpace(facebookAppId) && !string.IsNullOrWhiteSpace(facebookAppSecret))
{
    builder.Services.AddAuthentication().AddFacebook(options =>
    {
        options.AppId = facebookAppId;
        options.AppSecret = facebookAppSecret;
    });
}
//Menambahkan Service DbInitializer
builder.Services.AddScoped<IDbInitializer, DbInitializer>();
//Menambkan Service Interfacae , dan implementasi nya di yakni  Class
//Note: Scoped Adalah jenis Dependency Injection yang mana service yang sama akan dipanggil tiap dibutuhkan(Course part 69)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
//Menambah kan razor pager service
//agar project bisa menggunakan page razor dan services nya
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
//Menambahkan Middleware Authentication dan Authorization
app.UseAuthentication();
//Jika ada otentikasi, maka lanjutkan ke otorisasi
//Dilakukan Pemberian Hak Akses
app.UseAuthorization();
//Menambahkan Middleware Session
app.UseSession();
//Memanggil fungsi seed database
seedDatabase();
//Menambahkan Routing Razor page ke project 
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{area=Customer}/{controller=Home}/{action=Index}/{id?}");

app.Run();

void seedDatabase()
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
        //melakukan migrasi secara otomatis
        db.Initialize();
    }
}   

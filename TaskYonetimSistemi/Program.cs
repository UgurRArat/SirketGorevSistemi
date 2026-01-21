using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskYonetimSistemi.Data;

var builder = WebApplication.CreateBuilder(args);


// Veritabaný servisini projeye ekliyoruz
builder.Services.AddDbContext<UygulamaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity Servislerini Ekliyoruz
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    // Þifre Kurallarý (Geliþtirme aþamasýnda gevþek býrakalým)
    options.Password.RequireDigit = false; // Rakam zorunlu deðil
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 3; // En az 3 karakter
    options.Password.RequireNonAlphanumeric = false; // Özel karakter (!,*,.) zorunlu deðil
})
.AddEntityFrameworkStores<UygulamaDbContext>()
.AddDefaultTokenProviders();

// Giriþ Yapmamýþ Kullanýcýyý Yönlendirme Ayarý
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login"; // Giriþ yapmamýþsa buraya at
    options.AccessDeniedPath = "/Account/AccessDenied"; // Yetkisi yoksa buraya at
});


// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    try
    {
        // DÝKKAT: Senin projendeki Context adý "UygulamaDbContext" olduðu için burayý düzelttim.
        var db = scope.ServiceProvider.GetRequiredService<TaskYonetimSistemi.Data.UygulamaDbContext>();

        // Bu komut "Update-Database" iþlemini otomatik yapar.
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Migration hatasý oluþtu:");
        Console.WriteLine(ex.ToString());
    }
}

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    // Az önce yazdýðýmýz RoleSeeder sýnýfýný çaðýrýyoruz
    await TaskYonetimSistemi.Data.RoleSeeder.RolleriOlustur(services);
}



app.Run();

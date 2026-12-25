using BakeryShop.Web.DichVu;
using BakeryShop.Web.DuLieu;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Dang ky MVC (KHONG dung API / Swagger)
builder.Services.AddControllersWithViews();

// Ket noi PostgreSQL Supabase khi co bien moi truong ConnectionStrings__MacDinh
string? chuoiKetNoi = builder.Configuration.GetConnectionString("MacDinh");
if (string.IsNullOrWhiteSpace(chuoiKetNoi) == false)
{
    builder.Services.AddDbContext<BoBoiCanhDuLieu>(tuyChon =>
    {
        tuyChon.UseNpgsql(chuoiKetNoi);
    });
}

// Dang ky cac dich vu nghiep vu
builder.Services.AddSingleton<DichVuTinhGia>();
builder.Services.AddScoped<DichVuSanPham>();
builder.Services.AddScoped<DichVuHopQua>();

// Ho tro cong PORT tren Render khi chay Docker
string? congRender = Environment.GetEnvironmentVariable("PORT");
if (string.IsNullOrWhiteSpace(congRender) == false)
{
    builder.WebHost.UseUrls("http://0.0.0.0:" + congRender);
}

var app = builder.Build();

// Seed du lieu mau khi da ket noi PostgreSQL
if (string.IsNullOrWhiteSpace(chuoiKetNoi) == false)
{
    using (IServiceScope phamVi = app.Services.CreateScope())
    {
        BoBoiCanhDuLieu? boiCanh = phamVi.ServiceProvider.GetService<BoBoiCanhDuLieu>();
        if (boiCanh != null)
        {
            boiCanh.Database.EnsureCreated();
            KhoiTaoDuLieuMau.KhoiTaoDatabaseNeuTrong(boiCanh);
        }
    }
}

if (app.Environment.IsDevelopment() == false)
{
    app.UseExceptionHandler("/TrangChu/Loi");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

using Microsoft.EntityFrameworkCore;
using SaleManagerApi.Data;
using SaleManagerApi.Middleware;
using SaleManagerApi.Services;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Setup DbContext with PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<InventoryUpdateService>();
builder.Services.AddScoped<DodCalculationService>();
builder.Services.AddScoped<SystemLogService>();
builder.Services.AddSingleton<PickerRealtimeService>();
builder.Services.AddHostedService<SystemLogCleanupService>();

// Setup CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.SetIsOriginAllowed(origin => true) // Allow any origin
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Often needed with any origin if cookies are used, but we don't have them here. Actually SetIsOriginAllowed works well with AllowCredentials. Let's just do SetIsOriginAllowed.
    });
});

var app = builder.Build();

// Migrate Database on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate(); // Applies pending migrations on startup
    var dodService = scope.ServiceProvider.GetRequiredService<DodCalculationService>();
    await dodService.SeedDefaultRulesIfEmptyAsync(dbContext, forceUpsert: false);
    await dodService.SeedDefaultStatusConfigsIfEmptyAsync(dbContext, forceUpsert: false);

    // Ensure default Admin user "Tr" exists in Nhanviens with Admin permission
    var defaultAdminAuth = await dbContext.Admins
        .FirstOrDefaultAsync(a => a.Name.ToLower() == "tr");
    var defaultAdminNv = await dbContext.Nhanviens
        .FirstOrDefaultAsync(n => n.Mnv.ToLower() == "tr");
    const string allAdminPermissions = "Admin,Dashboard,ThuKho,BaoVe,Admin_NhaVanTai,Admin_LaiXe,Admin_NhanVien,Admin_PhanQuyen,Admin_KhoHang,Admin_BieuMau";

    if (defaultAdminNv == null)
    {
        dbContext.Nhanviens.Add(new SaleManagerApi.Models.Nhanvien
        {
            Mnv = "Tr",
            Tnv = "Admin mặc định",
            Chucdanh = "Admin",
            Vitri = "Nhân viên",
            Password = defaultAdminAuth?.Password ?? "123123",
            Permissions = allAdminPermissions
        });
        await dbContext.SaveChangesAsync();
    }
    else
    {
        var perms = (defaultAdminNv.Permissions ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .ToList();
        if (!perms.Contains("Admin", StringComparer.OrdinalIgnoreCase))
        {
            perms.Insert(0, "Admin");
            defaultAdminNv.Permissions = string.Join(",", perms);
            await dbContext.SaveChangesAsync();
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.UseMiddleware<SystemAuditMiddleware>();

app.MapControllers();

app.Run();

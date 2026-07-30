using RoomStyler.Data;
using RoomStyler.Repositories.Implementations;
using RoomStyler.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers with views
builder.Services.AddControllersWithViews();

// Register MongoDB Context as Singleton
builder.Services.AddSingleton<MongoDbContext>();

// Add HttpContextAccessor service
builder.Services.AddHttpContextAccessor();

// Register Repositories with Scoped Lifetime
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Configure Session State
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Enable Session Middleware
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
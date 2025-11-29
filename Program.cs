var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//añado los repos existentes
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IPresupuestoRepository, PresupuestoRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

// 2. añado esto para poder trabajar con Session/Cookies
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession(options =>
{
    // Tiempo de expiración de la sesión (ej: 30 minutos)
    options.IdleTimeout = TimeSpan.FromMinutes(30);

    // Solo accesible desde HTTP, no JavaScript (Seguridad) 
    options.Cookie.HttpOnly = true;

    // Necesaria para el funcionamiento básico, ignorando el consentimiento 
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();// añado esto para el uso de sesiones 
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

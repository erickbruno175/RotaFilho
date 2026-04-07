using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RotaFilho.Data.DbContext;
using RotaFilho.Entity;
using RotaFilho.Middleware;
using RotaFilho.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<FilhoService>();

builder.Services.AddDbContext<DbContextRotaFilho>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddTransient<EmailService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// ? ADICIONE ISSO
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/acesso"; // aqui você define a rota para a página de login
        options.AccessDeniedPath = "/acesso/negado";
    });

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseMiddleware<ExceptionMiddleware>();


// ?? ordem correta
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapGet("/", context =>
{
    context.Response.Redirect("/acesso");
    return Task.CompletedTask;
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Autenticar}/{id?}")
    .WithStaticAssets();

app.Run();
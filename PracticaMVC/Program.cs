using Microsoft.EntityFrameworkCore;
using PracticaMVC.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Default conection to database
//var defaultConection = builder.Configuration.GetConnectionString("DefaultConection");


//Register DB Context
builder.Services.AddDbContext<AplicationDbContext>(options =>
    options.UseSqlServer(
       builder.Configuration.GetConnectionString("ConexionSql")
      )
);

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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

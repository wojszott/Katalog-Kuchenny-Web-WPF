using Szott.KatalogKuchenny.BLC;

var builder = WebApplication.CreateBuilder(args);

var daoDll = builder.Configuration["AppSettings:DAODll"];
var blcLogic = new BLC(daoDll);

builder.Services.AddSingleton(blcLogic);

builder.Services.AddControllersWithViews();

//builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

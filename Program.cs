using GestionApprovisionnements.Data;
using GestionApprovisionnements.Services;
using GestionApprovisionnements.Services.Impl;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApprovisionnementDbContext>();

builder.Services.AddScoped<IApprovisionnementService, ApprovisionnementService>();
builder.Services.AddScoped<IFournisseurService, FournisseurService>();
builder.Services.AddScoped<IArticleService, ArticleService>();

builder.Services.AddControllersWithViews();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();  
app.UseStaticFiles();       
app.UseRouting();           
app.UseAuthorization();     
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Approvisionnement}/{action=Index}/{id?}");

app.Run();

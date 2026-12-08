using BetBetter.MVC.BusinessLogic;
using BetBetter.MVC.ServiceAccess;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IMatchLogic, MatchLogic>();
builder.Services.AddScoped<IMatchServiceAccess, MatchServiceAccess>();
builder.Services.AddScoped<IAccountLogic, AccountLogic>();
builder.Services.AddScoped<IAccountServiceAccess, AccountServiceAccess>();
builder.Services.AddScoped<IBetLogic, BetLogic>();
builder.Services.AddScoped<IBetServiceAccess, BetServiceAccess>();
builder.Services.AddScoped<ITransactionLogic, TransactionLogic>();
builder.Services.AddScoped<ITransactionServiceAccess, TransactionServiceAccess>();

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

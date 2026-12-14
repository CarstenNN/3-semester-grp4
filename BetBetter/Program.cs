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
builder.Services.AddScoped<IBettingGroupLogic, BettingGroupLogic>();
builder.Services.AddScoped<IBettingGroupServiceAccess, BettingGroupServiceAccess>();
builder.Services.AddScoped<IMembershipLogic, MembershipLogic>();
builder.Services.AddScoped<IMembershipServiceAccess, MembershipServiceAccess>();
builder.Services.AddDistributedMemoryCache();  // Registrerer en cache, som gør det muligt at gemme sessionsdata i serverens RAM. Bruges i forbindelse med simulering af Login.
builder.Services.AddSession(); // Registrerer de services vi skal brug for at håndtere Session State. Bruges i forbindelse med simulering af Login.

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
app.UseSession(); // Tilføjer Session Middleware til vores HTTP Request Pipeline. Bruges i forbindelse med simulering af Login.

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

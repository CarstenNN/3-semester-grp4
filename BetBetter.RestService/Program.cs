using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.RestService.BusinessLogic;
using BetBetter.RestService.BusinessLogic.Interfaces;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAccountLogic, AccountLogic>();
builder.Services.AddScoped<IAccountAccess, AccountAccess>();
builder.Services.AddScoped<IBettingGroupLogic, BettingGroupLogic>();
builder.Services.AddScoped<IBettingGroupAccess, BettingGroupAccess>();
builder.Services.AddScoped<IMembershipLogic, MembershipLogic>();
builder.Services.AddScoped<IMembershipAccess, MembershipAccess>();
builder.Services.AddScoped<IMatchAccess, MatchAccess>();
builder.Services.AddScoped<IMatchLogic, MatchLogic>();
builder.Services.AddScoped<IBetLogic, BetLogic>();
builder.Services.AddScoped<IBetAccess, BetAccess>();
builder.Services.AddScoped<ITransactionLogic, TransactionLogic>();
builder.Services.AddScoped<ITransactionAccess, TransactionAccess>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

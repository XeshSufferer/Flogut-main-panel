using Flogut_Main_Panel.Repository;
using Flogut_Main_Panel.Services;
using Flogut_Main_Panel.Services.Background;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddHttpClient();

builder.Services.AddSingleton<IMongoClient>(p =>
{
    return new MongoClient(builder.Configuration["MONGO_URI"]);
});

builder.Services.AddSingleton<IMongoDatabase>(p =>
{
    return p.GetRequiredService<IMongoClient>().GetDatabase(builder.Configuration["MONGO_DB_NAME"]);
});

builder.Services.AddSingleton<IProxiesRepository, ProxiesRepository>();
builder.Services.AddSingleton<IDomainConfigsRepository, DomainConfigsRepository>();
builder.Services.AddSingleton<IProxyService, ProxyService>();
builder.Services.AddHostedService<ProxiesStatusCheckerService>();


builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<Flogut_Main_Panel.Middleware.BearerAuthMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.UseHttpsRedirection();


app.Run();

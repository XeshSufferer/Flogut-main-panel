using Flogut_Main_Panel.Repository;
using Flogut_Main_Panel.Services.Background;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddSingleton<IMongoClient>(p =>
{
    return new MongoClient(builder.Configuration["MONGO_URI"]);
});
builder.Services.AddSingleton<IMongoDatabase>(p =>
{
    return p.GetRequiredService<IMongoClient>().GetDatabase(builder.Configuration["MONGO_DB_NAME"]);
});
builder.Services.AddSingleton<IProxiesRepository, ProxiesRepository>();

builder.Services.AddHostedService<ProxiesStatusCheckerService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.Run();

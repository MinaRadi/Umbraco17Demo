var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//1
builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddDeliveryApi()
    .AddComposers()
    .Build();

var app = builder.Build();

//2
await app.BootUmbracoAsync();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//3
app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });
app.Run();

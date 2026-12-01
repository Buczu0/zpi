using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;
using WebStore.Services.Configuration;
using Microsoft.Extensions.Options;
using WebStore.ViewModels.VM;
using WebStore.Web.Chat;
using WebStore.Web.Configuration;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WebStore")
        ?? throw new InvalidOperationException("Brak konfiguracji połączenia WebStore.")));
builder.Services.AddIdentityCore<User>()
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddWebStoreServices();
builder.Services.AddWebStoreApi(builder.Configuration);

var app = builder.Build();
_ = app.Services.GetRequiredService<IOptions<JwtOptionsVm>>().Value;
if (app.Configuration.GetValue<bool>("ShopDemo:Enabled"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await ShopDemoData.SeedAsync(scope.ServiceProvider, app.Configuration, app.Environment);
}
if (app.Configuration.GetValue<bool>("Lab5Demo:Enabled"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await ChatDemoData.SeedAsync(scope.ServiceProvider, app.Configuration, app.Environment);
}
await using (var scope = app.Services.CreateAsyncScope())
    await scope.ServiceProvider.GetRequiredService<BootstrapAccount>().RunAsync();
if (!app.Environment.IsDevelopment()) app.UseHsts();
if (app.Configuration.GetValue<bool>("DemoData:Enabled"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Dane demonstracyjne można przygotować wyłącznie w Development.");
    await using var scope = app.Services.CreateAsyncScope();
    await DemoData.SeedAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(),
        scope.ServiceProvider.GetRequiredService<TimeProvider>());
}
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseWebSockets();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "WebStore API v1"));
}
app.MapControllers();
app.MapHub<ChatHub>(ChatHub.Path, options =>
{
    options.CloseOnAuthenticationExpiration = true;
    if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Chat:LongPollingOnly"))
        options.Transports = HttpTransportType.LongPolling;
});
app.MapFallback(async context =>
{
    if (context.Request.Path.StartsWithSegments("/api") || context.Request.Path.StartsWithSegments("/swagger")
        || context.Request.Path.StartsWithSegments(ChatHub.Path))
    {
        context.Response.StatusCode = 404;
        return;
    }
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.SendFileAsync(Path.Combine(app.Environment.WebRootPath, "index.html"));
}).WithMetadata(new HttpMethodMetadata(["GET", "HEAD"]));
app.Run();

public partial class Program { }

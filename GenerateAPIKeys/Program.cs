using System.Net;
using GenerateAPIKeys;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
    "GenerateAPIKeys",
    "keys.db");

Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
DatabaseInitializer.Initialize(dbPath);

// Services
builder.Services.AddSingleton(new ApiKeyRepository(dbPath));
builder.Services.AddSingleton<ApiKeyService>();

builder.Services.AddRazorPages(options =>
{
  //  options.Conventions.AuthorizePage("/Keys", "AdminOnly");
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireAssertion(ctx =>
        {
            if (ctx.Resource is HttpContext http)
            {
                return http.Connection.RemoteIpAddress != null &&
                       IPAddress.IsLoopback(http.Connection.RemoteIpAddress);
            }
            return false;
        });
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();

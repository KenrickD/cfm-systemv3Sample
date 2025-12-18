var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<HttpService>();
builder.Services.AddScoped<AuthApiService>();
builder.Services.AddScoped<WorkRequest>();
builder.Services.AddSingleton<CryptographyHelper>();
builder.Services.Configure<CryptographySettings>(builder.Configuration.GetSection("CryptographySettings"));

// Add CORS policy
builder.Services.AddCors(options => {
    options.AddPolicy("AllowSpecificOrigin", policy => {
        policy.WithOrigins("https://localhost:7222")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowSpecificOrigin");
app.UseAuthorization();

void MapRoutesWithMiddleware(WebApplication app, string path) {
    app.MapWhen(context => context.Request.Path.StartsWithSegments(path), appBuilder => {
        appBuilder.UseMiddleware<AuthMiddleware>();
        appBuilder.UseEndpoints(endpoints => endpoints.MapControllers());
    });
}

// Apply middleware and routing for specific paths
MapRoutesWithMiddleware(app, "/helpdesk");
MapRoutesWithMiddleware(app, "/contacts");

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

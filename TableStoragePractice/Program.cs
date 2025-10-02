using TableStoragePractice.Services;

var builder = WebApplication.CreateBuilder(args);

// Added services to the container.
builder.Services.AddControllersWithViews();

// Register custom services
builder.Services.AddSingleton<TableStorageService>();

builder.Services.AddSingleton<ProductTableStorageService>();

builder.Services.AddSingleton<OrderTableStorageService>();

builder.Services.AddSingleton<ProductBlobStorageService>();

builder.Services.AddSingleton<OrderQueueStorageService>();

builder.Services.AddSingleton<FileStorageService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

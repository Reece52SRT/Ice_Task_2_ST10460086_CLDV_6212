using Azure.Data.Tables;
using Ice_Task_2_ST10460086_CLDV_6212.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string storageConnString = builder.Configuration.GetConnectionString("StorageAccount");
builder.Services.AddSingleton(new TableServiceClient(storageConnString));

// Register the generic table storage service
builder.Services.AddScoped(typeof(ITableStorageService<>), typeof(TableStorageService<>));
builder.Services.AddControllersWithViews();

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

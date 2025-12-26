using ApiProjeKampi.WebUI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
//Burada httpclient'a base ip address vererek hep aynı siteye veya adrese istek atmasını sağlıyoruz.
builder.Services.AddHttpClient("ollama", options => {
    options.BaseAddress = new Uri("http://localhost:11434/");
});
var ipAddress = "192.168.0.18";
//builder.WebHost.UseUrls($"https://*:7158;https://localhost:7158;https://ipAddress:7158;http://*:5011;http://localhost:5011;http://ipAddress:5011");
builder.WebHost.UseUrls($"https://*:7158;http://*:5011;");

// SignalR ekliyoruz
builder.Services.AddSignalR();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//Buraya signalr için hub sınıfı tanıtıyoruz.
app.MapHub<ChatHub>("/chathub");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

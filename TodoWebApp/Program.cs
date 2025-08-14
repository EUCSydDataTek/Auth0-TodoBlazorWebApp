using Blazored.Modal;
using Blazored.Toast;
using TodoWebApp;
using TodoWebApp.Components;
using TodoWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Typed HttpClient for TodoService - https://learn.microsoft.com/en-us/aspnet/core/blazor/call-web-api?view=aspnetcore-9.0#typed-httpclient
builder.Services.AddHttpClient<ITodoService, TodoService>(client =>
{
    client.BaseAddress = new Uri(AppConstants.BaseUrl);
});


// Blazored Repos: https://github.com/Blazored
builder.Services.AddBlazoredToast();
builder.Services.AddBlazoredModal();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


app.Run();

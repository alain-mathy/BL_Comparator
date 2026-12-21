using BL_Comparator.Client.Security;
using BL_Comparator.Client.Services;
using BL_Comparator.Shared.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;


var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });


builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, PersistentClientAuthenticationStateProvider>();

builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<IAddressService, ClientAddressService>();

builder.Services.AddScoped<IAuthService, ClientAuthService>();
builder.Services.AddScoped<IUserService, ClientUserService>();
builder.Services.AddScoped<IRoleService, ClientRoleService>();
builder.Services.AddScoped<IBrandService, ClientBrandService>();
builder.Services.AddScoped<ICategoryService, ClientCategoryService>();
builder.Services.AddScoped<IProductService, ClientProductService>();
builder.Services.AddScoped<IComparisonService, ClientComparisonService>();
builder.Services.AddScoped<ICloudinaryService, ClientCloudinaryService>();
builder.Services.AddScoped<ComparisonStateService>();
builder.Services.AddScoped<CurrencyStateService>();


await builder.Build().RunAsync();

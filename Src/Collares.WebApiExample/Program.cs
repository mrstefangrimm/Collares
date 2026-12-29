// Stefan Grimm, 2022-2026
// Released to public domain
// Please do not use this as a template for your Web service. This is example code to illustrate Collares.

using Collares.WebApiExample;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IShoppingListStore, InMemoryShoppingListStore>();
builder.Services.AddControllers();
builder.Services.Configure<RouteOptions>(options => options.LowercaseUrls = true);
builder.Services.AddSwaggerGen(c => {
  c.SwaggerDoc("v1", new OpenApiInfo { Title = "Collares.WebApiExample", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
  app.UseDeveloperExceptionPage();
  app.UseSwagger();
  app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Collares.WebApiExample v1"));
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }

using Microsoft.EntityFrameworkCore;
using WebApplication18.Data;
using WebApplication18.Services;

var builder = WebApplication.CreateBuilder(args);

// --- THE CORS LINE ---
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string connectionString = builder.Configuration.GetConnectionString("ProductsDatabase") ?? throw new InvalidOperationException();
builder.Services.AddDbContext<ProductsContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<IProductsServices, ProductsServices>();

builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngular",
        policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --- THE USE LINE ---
app.UseCors();

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
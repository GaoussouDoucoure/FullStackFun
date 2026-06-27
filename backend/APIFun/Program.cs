using APIFun.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// to make it okay for any client to grab something from our http
builder.Services.AddCors();

builder.Services.AddDbContext<FoodContext>(options => 
    options.UseSqlite(builder.Configuration["ConnectionStrings:FoodConnection"])
);

builder.Services.AddScoped<IFoodRepository, EFFoodRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

/* to make it okay for any client to grab something from our http, after we add line 14,
   we've to do this line 33. And paste in the url that our frontend is running on. */
app.UseCors(p => p.WithOrigins("http://localhost:3000"));

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

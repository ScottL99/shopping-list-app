using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 加入 Controller 支援
builder.Services.AddControllers();

// 允許其他URL access - (develop env only)
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowAll",
        policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()
    );
});

// 加入 DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=shopping_list.db")
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ------build-------
// ------APP --------

var app = builder.Build();

// if 在開發環境下（Swagger） -> means it wont work on real live app
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

// 啟用 Controller routing
app.MapControllers();

app.Run();

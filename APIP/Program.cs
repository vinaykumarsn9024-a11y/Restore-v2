using APIP.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 👉 ADD IT HERE
builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add controllers
builder.Services.AddControllers();

var app = builder.Build();


app.MapControllers();
DbInitializer.InitDb(app);

app.Run();

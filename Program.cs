using Microsoft.EntityFrameworkCore;
using MIDTERM_A1_BasicAuth.Controllers;
using MIDTERM_A1_BasicAuth.Middlewear;
using MIDTERM_A1_BasicAuth.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<MIDTERM_A1_BasicAuth.Data.BasicAuthDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BasicAuthDBContext") ??
    "Data Source=BasicAuthDB.db"));


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MIDTERM_A1_BasicAuth.Data.BasicAuthDBContext>();
    dbContext.Database.EnsureCreated();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseMiddleware<SampleMiddleWare>();

app.Run();


;
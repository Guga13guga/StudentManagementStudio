using Microsoft.EntityFrameworkCore;
using StudentManagementStudio.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<StudentsDbContext>(op =>
{
    op.UseSqlServer("Data Source = localhost\\SQLEXPRESS;Initial Catalog=StudentManagement;Trusted_Connection=True;TrustServerCertificate=true");
});


var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

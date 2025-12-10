using MediDocPortal.API.Extensions;
using MediDocPortal.API.Middlewares;
using MediDocPortal.Application.Extensions;
using MediDocPortal.Persistence;
using MediDocPortal.Persistence.Extensions;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);


builder.AddPresentation();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MediDocPortalDbContext>();

    if (app.Environment.IsDevelopment())
    {
        db.Database.Migrate();
    }
}
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseCors("MediDocPortal");

app.MapControllers();

app.Run();
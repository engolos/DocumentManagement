using DocumentManagement.Api.Extensions;
using DocumentManagement.Business.Extensions;
using DocumentManagement.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddApiRegistration(builder.Configuration);
builder.Services.AddBusinessRegistration();
builder.Services.AddInfrastructureRegistration();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

using FinTrack.API.Extensions;
using FinTrack.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDataAccess(builder.Configuration)
    .AddRepositories()
    .AddApplicationServices(builder.Configuration)
    .AddJwtAuthentication(builder.Configuration)
    .AddApiBehavior()
    .AddSwaggerWithJwt();



builder.Services.AddCors(options =>
{
    var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
    options.AddPolicy("Angular", policy => policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod());
});
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("Angular", policy =>
//    {
//        policy
//            .WithOrigins(
//                "http://fintrackui.runasp.net"
//            )
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//    });
//});
//Only for deployment
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

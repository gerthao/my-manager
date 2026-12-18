using System.Diagnostics;
using MyManager;
using MyManager.Http;
using MyManager.Routing;
using MyManager.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

// builder.RegisterModuleServices();

builder.Services.RegisterAutoDbContexts();
builder.Services.RegisterAutoServices();

// only works if an endpoint encounters an exception
builder.Services.AddProblemDetails(opts =>
{
    opts.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Extensions["traceId"] = Activity.Current?.Id ?? ctx.HttpContext.TraceIdentifier;
    };
});

builder.Services.AddCors(opts =>
{
    opts.AddPolicy(
        "ViteDevPolicy",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .WithExposedHeaders("Location");
        });
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseCors("ViteDevPolicy");
    app.MapOpenApi("openapi/v1.yaml");
}

/*app.UseWhen(context => app.Environment.IsDevelopment(), configuration =>
{
    configuration.Use(async (context, next) =>
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            await context.Response.WriteAsJsonAsync(new
            {
                Type = ex.GetType().FullName,
                Message = ex.Message,
                StackTrace = ex.StackTrace,
                Parameters = ex.Data // or use reflection on method params
            });
        }
    });
});*/

app.UseHttpsRedirection();

app.UseStatusCodePages();
app.UseExceptionHandler();

app.UseModuleMiddleware();
app.MapModuleEndpoints();
app.RegisterRoutes();

app.Run();
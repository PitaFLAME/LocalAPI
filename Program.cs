using LocalApiNet.Endpoints;
using LocalApiNet.Services;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<Mailer>();
builder.Services.AddSingleton<TicketCounter>();
builder.Services.AddSingleton<AssignmentScheduler>();
builder.Services.AddSingleton<SurveySender>();
builder.Services.AddValidation();

var app = builder.Build();

app.MapHealthEndpoints();

var apiKey = app.Configuration["Api:Key"];
if (string.IsNullOrEmpty(apiKey)) throw new InvalidOperationException("Api:Key is not set");

var secured = app.MapGroup("").AddEndpointFilter(async (context, next) =>
    context.HttpContext.Request.Headers["X-Api-Key"] == apiKey
        ? await next(context)
        : Results.Unauthorized());

secured.MapTicketEndpoints();
   
app.Run();
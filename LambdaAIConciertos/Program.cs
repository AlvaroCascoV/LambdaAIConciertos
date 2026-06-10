using LambdaAIConciertos.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add AWS Lambda support. When application is run in Lambda Kestrel is swapped out as the web server with Amazon.Lambda.AspNetCoreServer. This
// package will act as the webserver translating request and responses between the Lambda event source and ASP.NET Core.
builder.Services.AddAWSLambdaHosting(LambdaEventSource.RestApi);

builder.Services.AddTransient<SecretsService>();
builder.Services.AddTransient<AiService>();



var app = builder.Build();


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

//app.MapGet("/", () => "Welcome to running ASP.NET Core Minimal API on AWS Lambda");
app.MapGet("/ai", async (string? q, AiService aiService) =>
{
    if (string.IsNullOrWhiteSpace(q))
    {
        return Results.BadRequest("Missing question");
    }

    var answer = await aiService.AskAsync(q);

    return Results.Ok(answer);
});

app.Run();

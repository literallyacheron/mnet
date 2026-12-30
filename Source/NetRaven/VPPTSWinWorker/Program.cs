using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using VPPTSWinXWorker;

var builder = WebApplication.CreateSlimBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:277");
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run(async context =>
{
    if (context.Request.Method == HttpMethods.Post && context.Request.Path == "/vppt")
    {
        await new AsyncHandling().HandleHTTPAsync(context);
        return;
    }

    context.Response.StatusCode = StatusCodes.Status404NotFound;
});

await host.RunAsync();

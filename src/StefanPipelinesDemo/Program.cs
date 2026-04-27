using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TestingDemo.Api.Contracts;
using TestingDemo.Services;
using TestingDemo.Storage;
using TestingDemo.Storage.Interfaces;

namespace TestingDemo.Api
{
    public class Program
    {
        private static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<IDemoRepository, DemoRepository>();
            builder.Services.AddScoped<IDemoService, DemoService>();

            var app = builder.Build();

            app.MapPost("/demos",
            (IDemoService service, [FromBody] DemoRequestContract rq) =>
            {
                var created = service.CreateDemo(rq);
                return TypedResults.CreatedAtRoute(created, "GetSingleDemo", new { id = created.Id });
            });

            app.MapGet("/demos",
            (IDemoService service) =>
                TypedResults.Ok(service.GetAllDemos()));

            app.MapGet("/demos/{id}",
            Results<Ok<DemoResponseContract>, NotFound>
            (IDemoService service, [FromRoute] int id) =>
            {
                var demo = service.GetDemo(id);
                return demo is not null ? TypedResults.Ok(demo) : TypedResults.NotFound();
            }).WithName("GetSingleDemo");

            app.Run();
        }
    }
}
var builder = WebApplication.CreateBuilder(args);

//configure OTEL
builder.Servives.AddOpenTelemetry()
    .ConfigureResource( resource => resource
        .AddService("WeatherAPI", serviceVersion:"1.0.0"))
        .WithTracing(tracer => tracer
        .AddAspNetCoreInstrumentation()
        .AddConsoleExporter() //just prints spans in console
        .AddOtlpExporter(opt => 
        {
            opt.Endpoint = new Uri("http://localhost:4317");
        }
        )
        )
        .WithMetrics(metrics => metrics
        .AddAspNewCoreInstrumentation()
        .AddRuntimeInstrumentation()
        .AddConsoleExporter()
        );
    )




//after all the builders are serviced
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

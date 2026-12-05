using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace PortifyAPI.Features.Shared.OpenTelemetry;

public static class OpenTelemetryModule
{
    public static TBuilder AddOpenTelemetryDefaults<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();
            })
            .WithTracing(tracing =>
            {
                tracing.AddHttpClientInstrumentation();
            });


        return builder;
    }
}
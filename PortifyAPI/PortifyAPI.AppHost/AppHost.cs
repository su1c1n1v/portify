var builder = DistributedApplication.CreateBuilder(args);

var redis = builder
    .AddRedis("Redis", port: 6380)
    .WithImageTag("7.0.7-alpine")
    .WithDataVolume()
    .WithRedisInsight();

var api = builder
    .AddProject<Projects.PortifyAPI>("api")
    .WithReference(redis)
    .WaitFor(redis)
    .WithExternalHttpEndpoints();


builder
    .AddJavaScriptApp("web", "../../portify-web", "start")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();

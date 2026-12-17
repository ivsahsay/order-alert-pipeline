// Placeholder host. The real background worker is added in Step 4.
var builder = Host.CreateApplicationBuilder(args);
var host = builder.Build();
host.Run();
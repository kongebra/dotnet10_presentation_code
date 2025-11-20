var builder = DistributedApplication.CreateBuilder(args);

var redis = builder
    .AddRedis("cash");

var sqlserver = builder
    .AddSqlServer("sqlserver");

var db = sqlserver
    .AddDatabase("db");

builder.AddGolangApp(
    name: "go-app",
    workingDirectory: "../demo5-golang");

var webapi = builder
    .AddProject<Projects.Demo5_WebApi>("apix")
    .WithExternalHttpEndpoints()
    .WithReference(redis)
    .WithReference(db)
    .WaitFor(db);

builder
    .AddJavaScriptApp("frontend", "../demo5-frontend")
    // .WithYarn()
    .WithHttpEndpoint(env: "PORT")
    .WithReference(webapi);

builder.Build().Run();

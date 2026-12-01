var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres");
var redis = builder.AddRedis("redis");
var rabbitmq = builder.AddRabbitMQ("rabbitmq");

var collegeDb = postgres.AddDatabase("collegedb");

var api = builder.AddDotnetProject("college-api", "../College.Api/College.Api.csproj")
    .WithReference(collegeDb)
    .WithReference(redis)
    .WithReference(rabbitmq)
    .WaitFor(collegeDb)
    .WaitFor(redis)
    .WaitFor(rabbitmq);

var frontend = builder.AddViteApp("college-web", "../frontend")
    .WaitFor(api);

builder.Build().Run();
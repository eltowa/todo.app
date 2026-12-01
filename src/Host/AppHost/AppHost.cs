var builder = DistributedApplication.CreateBuilder(args);

// API: 
var api =  builder.AddDotnetProject("api", "../Api/Api.csproj");

builder.Build().Run();

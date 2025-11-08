var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ShopWorking_Api>("shopworking-api");

builder.Build().Run();

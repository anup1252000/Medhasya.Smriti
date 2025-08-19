var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Medhasya_Smriti_Api>("medhasya-smriti-api");

builder.Build().Run();

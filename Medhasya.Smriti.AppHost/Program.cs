var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Medhasya_Smriti_Api>("medhasya-smriti-api");

builder.AddProject<Projects.Medhasya_Smriti_Web>("medhasya-smriti-web");

builder.Build().Run();

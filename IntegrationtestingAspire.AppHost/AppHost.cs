var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.IntegrationtestingAspire_MVC>("integrationtestingaspire-mvc");

builder.Build().Run();

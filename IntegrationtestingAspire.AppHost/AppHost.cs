using System.Reflection;

var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver");

var creationScript = ReadDatabaseSchemaResource();

var database = sqlServer.AddDatabase("integrationtestingaspire").WithCreationScript(creationScript);

builder.AddProject<Projects.IntegrationtestingAspire_MVC>("integrationtestingaspire-mvc")
   .WaitFor(database)
   .WithEnvironment("Settings__Database__ConnectionString", () => sqlServer.Resource.ConnectionStringExpression.GetValueAsync(CancellationToken.None).Result);

builder.Build().Run();
return 0;

static string ReadDatabaseSchemaResource()
{
    //load the SQL script from the embedded resource
    var assembly = Assembly.GetAssembly(typeof(Program))!;
    var resourceName = "IntegrationtestingAspire.AppHost.Database.Schema.sql";
    using var stream = assembly.GetManifestResourceStream(resourceName);

    if (stream == null)
    {
        throw new Exception($"Resource '{resourceName}' not found.");
    }

    using var reader = new StreamReader(stream);

    return reader.ReadToEnd();
}

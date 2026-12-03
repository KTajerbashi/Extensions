var builder = DistributedApplication.CreateBuilder(args);

try
{
    builder.AddDotnetProject(
    "extensions-token-webapi",  // Resource name, used for service discovery
    @"..\Extensions.Token.WebApi\Extensions.Token.WebApi.csproj",  // Project path (relative to AppHost directory)
    options =>
    {
        // Optional: configure launch profile, etc.
    });

    // Key missing line: Build and Run
    builder.Build().Run();
}
catch (Exception ex)
{

	throw ex;
}
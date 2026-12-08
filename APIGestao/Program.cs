var builder = WebApplication.CreateBuilder(args);

var caminhoConfiguracao = Path.GetFullPath(
    Path.Combine(
        builder.Environment.ContentRootPath,
        "..",
        "V1Core",
        "DependenceInjection",
        "appsettings.json"
    )
);

if (!File.Exists(caminhoConfiguracao))
{
    throw new FileNotFoundException(
        "Não foi encontrado o appsettings.json do V1Core.",
        caminhoConfiguracao
    );
}


builder.Configuration.AddJsonFile(
    caminhoConfiguracao,
    optional: false,
    reloadOnChange: true
);

builder.Services.AddControllers();

builder.Services.AddOpenApi();


ConfigurationDependence.ConfigureServices(
    builder.Services,
    builder.Configuration
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
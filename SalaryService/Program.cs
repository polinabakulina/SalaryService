using System.Reflection;
using SalaryService.Services;
using SalaryService.Services.Tax;

var builder = WebApplication.CreateBuilder(args);

// Слушать входящие соединения на порту 80 внутри контейнера
builder.WebHost.UseUrls("http://0.0.0.0:80");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

builder.Services.AddScoped<SalaryCalculator>();

builder.Services.AddHttpClient<TaxRulesService>(client =>
{
    client.BaseAddress = new Uri("https://calcbloc.com/");
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
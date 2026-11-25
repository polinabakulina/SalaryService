var builder = WebApplication.CreateBuilder(args);

// Слушать входящие соединения на порту 80 внутри контейнера
builder.WebHost.UseUrls("http://0.0.0.0:80");

// Добавление сервисов
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger доступен и в Production для проверки API
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();

using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);// 1. 创建构建器

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers(); // 2. 注册服务（依赖注入）
builder.Services.AddScoped<ITodoService, TodoService>();  // 这行是新加的,注册接口、服务，注入
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();  // 添加Swagger

var app = builder.Build(); // 3. 构建应用

// 移除 if 判断，让 Swagger 在所有环境下都可用
app.MapOpenApi();
app.UseSwagger();  // 4. 配置中间件管道// 添加Swagger
app.UseSwaggerUI(); // 添加SwaggerUI

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // 开发环境特有的配置（如果有的话）
    //app.MapOpenApi();
    //app.UseSwagger();  // 4. 配置中间件管道// 添加Swagger
    //app.UseSwaggerUI(); // 添加SwaggerUI
}

//app.UseHttpsRedirection();// 本地开发时暂时禁用

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.UseAuthorization();
app.MapControllers();// 这行必须有！它负责映射所有控制器路由

app.Run();// 6. 运行

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

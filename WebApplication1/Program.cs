var builder = WebApplication.CreateBuilder(args);

// 1. 註冊服務並設定 JSON 格式（確保前後端欄位名稱一致）
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 這行保證後端的 Subject 傳到前端不會變成小寫的 subject
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// 2. 設定 CORS 策略
builder.Services.AddCors(options =>
{
    options.AddPolicy("LenientPolicy",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 重要修正：必須填入剛才定義的策略名稱 "LenientPolicy"
app.UseCors("LenientPolicy");

app.UseAuthorization();

// 核心：映射控制器
app.MapControllers();

app.Run();

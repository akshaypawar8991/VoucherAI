using VoucherAI.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Register Services ──
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ── Register our custom services ──
builder.Services.AddScoped<AIService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<DatabaseService>();
//builder.Services.AddScoped<PromptService>();

// ── Allow all CORS (for Postman & frontend) ──
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ── Middleware ──
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();
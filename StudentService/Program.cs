var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register HttpClient for CourseService.
// The BaseAddress used here should match the address where CourseService runs.
builder.Services.AddHttpClient("CourseService", client =>
{
    client.BaseAddress = new Uri("https://localhost:5133"); // CourseService URL
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

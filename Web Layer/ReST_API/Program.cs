using System.Drawing.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
	c.CustomSchemaIds(i => i.FullName);
	c.MapType<IFormFile>(() => new Microsoft.OpenApi.Models.OpenApiSchema { Type = "string", Format = "binary" });
	var filePath = Path.Combine(System.AppContext.BaseDirectory, "NCSF.Portal.WebLayer.ReST_API.xml");
	c.IncludeXmlComments(filePath);
});
builder.Services.AddCors(p => p.AddPolicy("AllowAll", builder =>
{
	builder.WithOrigins("*").AllowAnyMethod().AllowAnyHeader().WithExposedHeaders("content-disposition");
}));

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

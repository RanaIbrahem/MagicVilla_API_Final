var builder = WebApplication.CreateBuilder(args);
//i do not use OpenApi configuration , i use the swagger configuration

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //i use the swagger configuration instead of OpenApi so i do not need to the routing
    // app.MapOpenApi();
    //app.UseSwaggerUI(options =>
    //{
    //    options.SwaggerEndpoint("/openapi/v1.json", "Magic VillaAPI");
    //});
    app.UseSwagger();
    app.UseSwaggerUI();
     //and modify the launch settings.json
     //to make the swager the default page
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

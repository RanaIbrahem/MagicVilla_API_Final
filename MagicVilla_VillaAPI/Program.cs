using MagicVilla_VillaAPI;
using MagicVilla_VillaAPI.Data;
using MagicVilla_VillaAPI.Repository;
using MagicVilla_VillaAPI.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
//i do not use OpenApi configuration , i use the swagger configuration

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultSQLConnection"));
});
builder.Services.AddScoped<IVillaRepository, VillaRepository>();
builder.Services.AddScoped<IVillaNumberRepository, VillaNumberRepository>();
builder.Services.AddAutoMapper(typeof(MappingConfig));
//edit this service for patch http request
//with 2 packages
builder.Services.AddControllers(options =>
{
    //to display error massage when the user ask for another type 
    //except the json and xml =>error 406 not acceptable
    //options.ReturnHttpNotAcceptable = true;
}).AddNewtonsoftJson().AddXmlDataContractSerializerFormatters();
//AddXmlDataContractSerializerFormatters()=>to return data as xml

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

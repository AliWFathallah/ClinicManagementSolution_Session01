
using ClinicManagement.Contexts;
using ClinicManagement.Profiles;
using ClinicManagement.Repositories.Classes;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            /*
             1] object creation from controller [controller activation]
             2] model binding
             3] model validation
             4] formatting http response
             */
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();

            // for minimal apis
            //builder.Services.AddEndpointsApiExplorer();

            // register swagger generator --> generate OpenApi JSON Doc describing the APIs
            builder.Services.AddSwaggerGen();



            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            #region Repositories

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); 
            #endregion

            #region Services

            builder.Services.AddScoped<IClinicService, ClinicService>(); 
            builder.Services.AddScoped<IDoctorService, DoctorService>(); 
            #endregion



            var app = builder.Build();

            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // create an endpoint that expose the api documentation as json
                // http://localhost:5187/openapi/v1.json
                //app.MapOpenApi();
                //app.MapOpenApi("openapi/v2.json");


                // middleware making the generated doc accessible over http
                // http://localhost:5187/swagger/v1/swagger.json
                app.UseSwagger();


                // middleware -> explore and test the apis from the UI
                app.UseSwaggerUI();

            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            // map controller action as endpoints
            // allow incoming request to reach the correct controller endpoint
            // base on route attribue [Route], [HttpGet], [HttpPost]
            app.MapControllers();

            app.Run();
        }
    }
}

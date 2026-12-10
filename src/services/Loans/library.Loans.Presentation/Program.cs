
using library.Loans.Application.Interfaces;
using library.Loans.Application.Services;
using library.Loans.Domain.Exceptions;
using library.Loans.Infrastructure;
using System.Threading.Tasks;

namespace library.Loans.Presentation
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddScoped<ILoanService, LoanService>();
            //builder.Services.AddSingleton<ILoanRepository, InMemoryLoanRepository>();
            builder.Services.AddInfrastructure(builder.Configuration);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                await app.Services.SeedDatabaseAsync();
            }

            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (DomainException ex)
                {
                    context.Response.StatusCode = 422;

                    await context.Response.WriteAsJsonAsync(new
                    {
                        code = ex.Code,
                        message = ex.Message
                    });
                }
                catch (KeyNotFoundException ex)
                {
                    context.Response.StatusCode = 404;

                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = ex.Message
                    });
                }
                catch (ArgumentException ex)
                {
                    context.Response.StatusCode = 400;

                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = ex.Message
                    });
                }
            });

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}

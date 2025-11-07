using Microsoft.EntityFrameworkCore;
using TestBackend.Services;
using TestBackend.Services.Abstraction;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        builder.Services.AddDbContext<TestBackend.Data.BookingDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddScoped<IBookingService, BookingService>();

        builder.Services.AddCors(opt =>
        {
            opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TestBackend.Data.BookingDbContext>();
            db.Database.EnsureCreated();

            if (!db.Rooms.Any())
            {
                db.Rooms.AddRange(new[]
                {
                    new TestBackend.Data.Model.Room { Name = "A", Capacity = 5 },
                    new TestBackend.Data.Model.Room { Name = "B", Capacity = 10 },
                });
                db.SaveChanges();
            }
        }

        app.UseCors();
        app.Run();
    }
}
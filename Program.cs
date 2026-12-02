using ForestDeptNew.Models;
using Microsoft.EntityFrameworkCore;
//using Serilog;                          

namespace ForestDeptNew
{
    public class Program
    {
        public static void Main(string[] args)
        {





            var builder = WebApplication.CreateBuilder(args);

            //builder.Host.UseSerilog((ctx, lc) => lc
            //    .WriteTo.MSSqlServer(
            //        connectionString: builder.Configuration
            //                         .GetConnectionString("DefaultConnection"),
            //        sinkOptions: new MSSqlServerSinkOptions
            //        {
            //            TableName = "ErrorLogs",
            //            AutoCreateSqlTable = true
            //        })
            //    .MinimumLevel.Error()
            //);


            builder.Services.AddControllersWithViews();

            builder.Services.AddSession();

            builder.Services.AddAuthorization();

            builder.Services.AddScoped<ReportService>();


            builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();




            var app = builder.Build();

            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseSwagger();
            //    app.UseSwaggerUI();
            //}

            app.UseStaticFiles();


            app.UseStaticFiles();
            app.UseHttpsRedirection();

            //app.UseSerilogRequestLogging();

            app.UseSession();
            app.UseRouting();

            app.UseAuthorization();


            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=ForestDept}/{action=Index1}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}






//using Microsoft.EntityFrameworkCore;

//var builder = WebApplication.CreateBuilder(args);

//// Register services
//builder.Services.AddControllers();
//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddScoped<ReportService>(); // ? register your service

//var app = builder.Build();

//app.UseStaticFiles(); // ? serves wwwroot/exports/ folder
//app.MapControllers();
//app.Run();
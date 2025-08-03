using Microsoft.EntityFrameworkCore;
using Soqia_Application.Data;
using Soqia_Application.Services;

namespace Soqia_Application
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //  ﬂÊÌ‰ ﬁ«⁄œ… «·»Ì«‰« 
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //  ﬂÊÌ‰ «·Ã·”… (Session)
            builder.Services.AddDistributedMemoryCache(); // „ÿ·Ê» ··‹ Session
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // „œ… «‰ Â«¡ «·’·«ÕÌ…
                options.Cookie.HttpOnly = true; // √„«‰ ≈÷«›Ì
                options.Cookie.IsEssential = true; // ÷—Ê—Ì ··⁄„·
                options.Cookie.Name = "SoqiaAppSession"; // «”„ „Œ’’
            });

            // ≈÷«›… «·Œœ„«  «·√Œ—Ï
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<SessionHelper>();
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            // ≈÷«›… middleware «·Ã·”… ﬁ»· Authorization
            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
using Project.Models;
using Microsoft.EntityFrameworkCore;
using Project.Models;
using Microsoft.AspNetCore.Identity;
using System.Diagnostics;
using Microsoft.Extensions.Options;
namespace Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<StoreContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();

            var app = builder.Build();
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSession();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<StoreContext>();

            /*var random = new Random();
            var customerIds = context.Users.Where(u => u.Role == "Client").Select(u => u.UserId).ToList();
            int totalReviews = 100_000;
            var reviews = new List<Review>(totalReviews);
            for (int i = 0; i < totalReviews; i++)
            {
                reviews.Add(new Review
                {
                    Rate = random.Next(1, 6), // 1-5
                    Comment = "none",
                    ClientId = customerIds[random.Next(customerIds.Count)]
                });
                if (reviews.Count == 5000)
                {
                    context.Review.AddRange(reviews);
                    context.SaveChanges();
                    reviews.Clear();
                    Console.WriteLine($"{i + 1} reviews added...");
                }
            }
            if (reviews.Count > 0)
            {
                context.Review.AddRange(reviews);
                context.SaveChanges();
                Console.WriteLine($"{totalReviews} reviews added in total.");
            }*/

            RunQueriesAsyncOrders(app).GetAwaiter().GetResult(); //завдання 1 - запит послідовно і паралельно

            RunQueriesAsyncReviews(app).GetAwaiter().GetResult(); //завдання 4 - запит послідовно і паралельно після вставки 100000

            RunQueriesParallelization(app).GetAwaiter().GetResult(); //завдання 5 - порівняння PLINQ, Threads, TPL

            app.Run();

        }
        private static async Task RunQueriesAsyncOrders(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<StoreContext>>();
            var stopwatch = new Stopwatch();
            //послідовний запит
            stopwatch.Start();
            using (var context = new StoreContext(options))
            {
                var sequentialResult = await context.Orders.Where(o => o.TotalAmount > 1000).ToListAsync();
            }
            stopwatch.Stop();
            Console.WriteLine("Sequential query (TotalPrice > 1000):");
            Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms\n");
            //паралельний запит
            stopwatch.Restart();
            using var contextA = new StoreContext(options);
            using var contextB = new StoreContext(options);
            var task1 = contextA.Orders.Where(o => o.TotalAmount > 1000 && o.TotalAmount <= 1500).ToListAsync();
            var task2 = contextB.Orders.Where(o => o.TotalAmount > 1500).ToListAsync();
            var parallelResults = (await Task.WhenAll(task1, task2)).SelectMany(x => x).ToList();
            stopwatch.Stop();
            Console.WriteLine("Parallel query (TotalPrice > 1000):");
            Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms\n");
        }
        private static async Task RunQueriesAsyncReviews(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<StoreContext>>();
            var stopwatch = new Stopwatch();
            int batchSize = 50000; //розмір батчу
            //послідовний запит
            stopwatch.Start();
            using (var context = new StoreContext(options))
            {
                var sequentialResult = await context.Review.Where(r => r.Rate >= 2).ToListAsync();
            }
            stopwatch.Stop();
            Console.WriteLine("Sequential query");
            Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms\n");
            //паралельний запит 
            stopwatch.Restart();
            using var contextA = new StoreContext(options);
            using var contextB = new StoreContext(options);
            var task1 = contextA.Review.Where(r => r.Rate >= 2).OrderBy(r => r.ReviewId) .Take(batchSize).ToListAsync();
            var task2 = contextB.Review.Where(r => r.Rate >= 2).OrderBy(r => r.ReviewId).Skip(batchSize).Take(batchSize).ToListAsync();
            var parallelResults = (await Task.WhenAll(task1, task2)).SelectMany(x => x).ToList();
            stopwatch.Stop();
            Console.WriteLine("Parallel query");
            Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms\n");
        }
        private static async Task RunQueriesParallelization(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var options = scope.ServiceProvider.GetRequiredService<DbContextOptions<StoreContext>>();
            var stopwatch = new Stopwatch();
            int batchSize = 50000;
            int degreeOfParallelism = 4; //кількість ядер
            int totalQueries = 2; //кількість паралельних запитів

            //PLINQ (паралельна обробка в пам'яті)
            stopwatch.Restart();
            List<Review> allReviews;
            using (var context = new StoreContext(options))
            {
                allReviews = await context.Review.ToListAsync();
            }
            var plinqResult = allReviews.AsParallel().WithDegreeOfParallelism(degreeOfParallelism).Where(r => r.Rate >= 2).ToList();
            stopwatch.Stop();

            Console.WriteLine($"PLINQ ({degreeOfParallelism} core)");
            Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms\n");

            //Threads (багатопоточність)
            stopwatch.Restart();
            var threadResults = new List<Review>();
            var thread1 = new Thread(() =>
            {
                using var ctx = new StoreContext(options);
                var result = ctx.Review.Where(r => r.Rate >= 2).OrderBy(r => r.ReviewId).Take(batchSize).ToList();
                lock (threadResults)
                {
                    threadResults.AddRange(result);
                }
            });
            var thread2 = new Thread(() =>
            {
                using var ctx = new StoreContext(options);
                var result = ctx.Review.Where(r => r.Rate >= 2).OrderBy(r => r.ReviewId).Skip(batchSize).Take(batchSize).ToList();
                lock (threadResults)
                {
                    threadResults.AddRange(result);
                }
            });

            thread1.Start();
            thread2.Start();
            thread1.Join(); //Thread1
            thread2.Join(); //Thread2 
            stopwatch.Stop();

            Console.WriteLine("Threads (2 threads)");
            Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms.");

            //TPL 
            stopwatch.Restart();
            using var contextA = new StoreContext(options);
            using var contextB = new StoreContext(options);
            var task1 = contextA.Review.Where(r => r.Rate >= 2).OrderBy(r => r.ReviewId).Take(batchSize).ToListAsync();
            var task2 = contextB.Review.Where(r => r.Rate >= 2).OrderBy(r => r.ReviewId).Skip(batchSize).Take(batchSize).ToListAsync();

            var results = (await Task.WhenAll(task1, task2)).SelectMany(x => x).ToList();
            stopwatch.Stop();

            Console.WriteLine("TPL");
            Console.WriteLine($"Execution time: {stopwatch.ElapsedMilliseconds} ms. ");
        }
    }
}
using BenchmarkDotNet.Attributes;
using Dapper;
using EFCoreOptimizationApp.Dtos;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EFCoreOptimizationApp
{
    [MemoryDiagnoser]
    public class DbBenchmarks
    {
        private string _connectionString = "Host=localhost;Port=5432;Database=e_commerce_perf;Username=admin;Password=super_secret_password_123";
        private AppDbContext _efContext;
        private NpgsqlConnection _dapperConnection;

        [GlobalSetup]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(_connectionString)
                .Options;

            _efContext = new AppDbContext(options);

            _dapperConnection = new NpgsqlConnection(_connectionString);
            _dapperConnection.Open();
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            _efContext.Dispose();
            _dapperConnection.Dispose();
        }

        [Benchmark]
        public async Task<List<OrderDto>> EfCore_Select_Projection()
        {
            return await _efContext.Orders
                .AsNoTracking()
                .Where(o => o.Status == "Paid" && o.User.Email == "user_15@example.com")
                .OrderByDescending(o => o.OrderDate)
                .Take(20)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    OrderDate = o.OrderDate
                })
                .ToListAsync();
        }

        [Benchmark]
        public async Task<List<OrderDto>> Dapper_Raw_Sql()
        {
            var sql = @"
            SELECT o.id, o.total_amount as TotalAmount, o.status, o.order_date as OrderDate 
            FROM orders o
            JOIN users u ON o.user_id = u.id
            WHERE u.email = 'user_15@example.com' AND o.status = 'Paid'
            ORDER BY o.order_date DESC
            LIMIT 20";

            var result = await _dapperConnection.QueryAsync<OrderDto>(sql);
            return result.ToList();
        }
    }
}

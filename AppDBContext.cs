//using System.Data.Entity;
using Microsoft.EntityFrameworkCore;
using static MyWebApp.Users.User;
namespace MyWebApp
{
    public class AppDBContext:DbContext
    {
        public DbSet<UserInfo> Users { get; set; }

        private readonly IConfiguration configuration;

        public AppDBContext(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 读取appsettings.json中的MySQL连接字符串
            var connectionString = configuration.GetConnectionString("babydiary");

            // 配置使用Pomelo的MySQL驱动，并指定MySQL版本（8.0）
            optionsBuilder.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 45)))
                .EnableSensitiveDataLogging(); // 开发环境启用敏感数据日志，方便调试（生产环境关闭）
        }

    }
}

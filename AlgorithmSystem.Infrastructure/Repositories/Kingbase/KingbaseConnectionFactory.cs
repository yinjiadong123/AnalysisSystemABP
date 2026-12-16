using System;
using System.Threading;
using System.Threading.Tasks;
using Kdbndp;
using Microsoft.Extensions.Configuration;

namespace AlgorithmSystem.Infrastructure.Repositories.Kingbase
{
    /// <summary>
    /// 默认的 Kingbase 连接工厂。
    /// 连接串来自 <c>ConnectionStrings:Kingbase</c>（与气溶胶链路 <c>Default</c> 分离）。
    /// </summary>
    public class KingbaseConnectionFactory : IKingbaseConnectionFactory
    {
        private readonly string _connectionString;

        public KingbaseConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Kingbase")
                                ?? throw new InvalidOperationException(
                                    "未在 appsettings.json 中找到 ConnectionStrings:Kingbase。");
        }

        public async Task<KdbndpConnection> OpenAsync(CancellationToken cancellationToken = default)
        {
            var conn = new KdbndpConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            return conn;
        }
    }
}

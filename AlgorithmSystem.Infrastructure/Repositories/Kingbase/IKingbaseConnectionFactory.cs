using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Kdbndp;

namespace AlgorithmSystem.Infrastructure.Repositories.Kingbase
{
    /// <summary>
    /// 人大金仓（KingbaseES V009R001）连接工厂抽象。
    /// 屏蔽 Kdbndp 细节，便于单元测试时 mock。
    /// </summary>
    public interface IKingbaseConnectionFactory
    {
        /// <summary>
        /// 创建并打开一个新的 Kdbndp 连接（调用方负责 Dispose）。
        /// </summary>
        Task<KdbndpConnection> OpenAsync(CancellationToken cancellationToken = default);
    }
}

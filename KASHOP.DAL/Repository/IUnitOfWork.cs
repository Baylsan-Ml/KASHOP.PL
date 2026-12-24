using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.DAL.Repository
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        
        ICategoryRepository CategoryRepository { get; }
        IProductRepository ProductRepository { get; }
        ICartRepository CartRepository { get; }
        IOrderRepository OrderRepository { get; }
        IRefreshTokenRepository RefreshTokenRepository { get; }
        Task<int> CompleteAsync(CancellationToken cancellationToken = default);

    }
}

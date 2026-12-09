namespace Ecommerce.System.API.Reposetories
{
    public interface IUnitOfWork : IDisposable
    {
        IReposetory<Category> Categories { get; }
        IReposetory<Brand> Brands { get; }
        IReposetory<Product> Products { get; }
        IReposetory<ApplicationUserOTP> ApplicationUserOTPs { get; }
        IReposetory<ProductColor> ProductColors { get; }
        IReposetory<ProductSubImg> ProductSubImgs { get; }


        Task<int> CommitAsync(CancellationToken cancellationToken = default);
    }
}

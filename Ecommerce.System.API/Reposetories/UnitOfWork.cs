
namespace Ecommerce.System.API.Reposetories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _context;

        private IReposetory<Category>? _categories;
        private IReposetory<ApplicationUserOTP>? _applicationUserOTPs;
        private IReposetory<Brand>? _brands;
        private IReposetory<Product>? _products;
        private IReposetory<ProductColor>? _productColors;
        private IReposetory<ProductSubImg>? _productSubImgs;

        public UnitOfWork(ApplicationDBContext context)
        {
            _context = context;
        }

        // 🆕 [إضافة من عندي]: إنشاء الـ Repository عند أول استخدام فقط بنفس الـ _context
        public IReposetory<Category> Categories => _categories ??= new Reposetory<Category>(_context);
        public IReposetory<Brand> Brands => _brands ??= new Reposetory<Brand>(_context);
        public IReposetory<Product> Products => _products ??= new Reposetory<Product>(_context);
        public IReposetory<ProductColor> ProductColors => _productColors ??= new Reposetory<ProductColor>(_context);
        public IReposetory<ProductSubImg> ProductSubImgs => _productSubImgs ??= new Reposetory<ProductSubImg>(_context);
        public IReposetory<ApplicationUserOTP> ApplicationUserOTPs => _applicationUserOTPs ??= new Reposetory<ApplicationUserOTP>(_context);

        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        // 🆕 [إضافة من عندي]: تنفيذ Dispose لقفل الـ DbContext عند انتهاء الاستخدام
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

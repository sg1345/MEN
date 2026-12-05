namespace MEN.Data.Repository
{
    public class BaseRepository : IDisposable
    {
        private bool isDisposed = false;
        private readonly MENDbContext _dbContext;

        protected BaseRepository(MENDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        protected MENDbContext DbContext => _dbContext;

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected void Dispose(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                {
                    _dbContext.Dispose();
                }           
            }
            isDisposed = true;
        }
    }
}

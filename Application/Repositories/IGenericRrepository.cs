namespace Application.Repositories
{
    // Content CRUD Operation
    public interface IGenericRrepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        IQueryable<T> GetAll();
        Task InsertAsync(T entity);
        void Update(T entitiy);
        void Delete(T entitiy);
        Task<int> SaveChangesAsync();


        //Get All Data from Server to Back-End --> List
        //1- Task <IEnumerable<T>> GetAll();

        //Get All Data from Server to Database
        //2- Task <IQueryable<T>> GetAllUser();
    }
}

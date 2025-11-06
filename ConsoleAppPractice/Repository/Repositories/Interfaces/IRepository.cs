using Domain.Common;

namespace Repository.Repositories.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        void Create(T data);
        void Update(int id, T data);
        void Delete(int id);

        T Get(Predicate<T> predicate);
        List<T> GetAll(Predicate<T>? predicate);

    }
}

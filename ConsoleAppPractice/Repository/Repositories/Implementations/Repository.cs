using Domain.Common;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories.Implementations
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        public void Create(T data)
        {
            try
            {
                if (data is null) { throw new NotFoundException("Data Not Found!"); }

                AppDbContext<T>.datas.Add(data);

            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public T Get(Predicate<T> predicate)
        {
            throw new NotImplementedException();
        }

        public List<T> GetAll(Predicate<T>? predicate)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, T data)
        {
            throw new NotImplementedException();
        }
    }
}

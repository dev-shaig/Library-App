using Domain.Models;
using Repository.Data;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
    public class LibraryRepository : IRepository<Library>
    {
        public void Create(Library data)
        {
            try
            {

                if (data is null) { throw new Exception("Data Not Found!"); }

                AppDbContext<Library>.datas.Add(data);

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

        public Library Get(Predicate<Library> predicate)
        {
            throw new NotImplementedException();
        }

        public List<Library> GetAll(Predicate<Library>? predicate)
        {
            throw new NotImplementedException();
        }

        public void Update(int id, Library data)
        {
            throw new NotImplementedException();
        }
    }
}

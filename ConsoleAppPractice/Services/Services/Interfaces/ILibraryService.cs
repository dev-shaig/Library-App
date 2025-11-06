using Domain.Models;


namespace Services.Services.Interfaces
{
    public interface ILibraryService
    {
        Library Create(Library library);
        Library Update(int id,  Library library);
        Library Get(Predicate<Library> predicate);
        List<Library> GetAll(Predicate<Library> predicate);
        void Delete(int id);
    }
}

using MinimalAPISMovies.Entities;

namespace  MinimalAPISMovies.Repositories
{
    public interface IGenresRepository
    {
        Task<int> Create(Genre genre);
    }
}
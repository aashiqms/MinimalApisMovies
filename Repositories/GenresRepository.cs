using Dapper;
using Microsoft.Data.SqlClient;
using MinimalAPISMovies.Entities;

namespace MinimalAPISMovies.Repositories
{
    public class GenresRepository : IGenresRepository
    {
        private readonly string? connectionString;

        public GenresRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public async Task<int> Create(Genre genre)
        {
            // Using allows to dispose the connection object automatically from SqlConnection
            using (var connection = new SqlConnection(connectionString))
            {
                var query = @"insert into Genres (Name)
                    values (@Name);

                    select SCOPE_IDENTITY()";
                var id = await connection.QuerySingleAsync<int>(query, genre);
                genre.Id = id;
                return id;
            }

        }
    }
    
}
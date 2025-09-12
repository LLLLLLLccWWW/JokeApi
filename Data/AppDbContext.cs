using JokeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace JokeApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Joke> Jokes => Set<Joke>();
    }
}
using JokeApi.Models;
using JokeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace JokeApi.Services
{
    public class JokeService
    {
        private readonly AppDbContext _context;

        public JokeService(AppDbContext context)
        {
            _context = context;
        }
        // private readonly List<Joke> _jokes = new List<Joke>
        // {
        //     new Joke { Id = 1, Content = "Why don't scientists trust atoms? Because they make up everything!" },
        //     new Joke { Id = 2, Content = "Why did the scarecrow win an award? Because he was outstanding in his field!" },
        //     new Joke { Id = 3, Content = "Why don't skeletons fight each other? They don't have the guts." }
        // };

        // public List<Joke> GetAll() => _jokes;
        public List<Joke> GetAll() => _context.Jokes.ToList();

        public Joke GetRandom()
        {
            // var rnd = new Random();
            // int index = rnd.Next(_jokes.Count);
            // return _jokes[index];

            var jokes = _context.Jokes.ToList();
            if (!jokes.Any())
            {
                return new Joke { Id = 0, Content = "No jokes available." };
            }

            var rnd = new Random();
            int index = rnd.Next(jokes.Count);
            return jokes[index];
        }

        public void Add(Joke joke)
        {
            // joke.Id = _jokes.Max(j => j.Id) + 1;
            // _jokes.Add(joke);

            _context.Jokes.Add(joke);
            _context.SaveChanges();
        }

        public bool Delete(int id)
        {
            // var joke = _jokes.FirstOrDefault(j => j.Id == id);
            // if (joke != null)
            // {
            //     _jokes.Remove(joke);
            //     return true;
            // }
            // else
            // {
            //     return false;
            // }

            var joke = _context.Jokes.FirstOrDefault(j => j.Id == id);
            if (joke == null) return false;

            _context.Jokes.Remove(joke);
            _context.SaveChanges();
            return true;
        }

        public Joke? GetById(int id) => _context.Jokes.FirstOrDefault(j => j.Id == id);
        public void Update(Joke joke)
        {
            _context.Jokes.Update(joke);
            _context.SaveChanges();
        }
        public List<Joke> Search(string keyword)
        {
            return _context.Jokes
                .Where(j => j.Content.Contains(keyword))
                .ToList();
        }
    }
}
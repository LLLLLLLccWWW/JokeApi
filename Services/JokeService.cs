using JokeApi.Models;

namespace JokeApi.Services
{
    public class JokeService
    {
        private readonly List<Joke> _jokes = new List<Joke>
        {
            new Joke { Id = 1, Content = "Why don't scientists trust atoms? Because they make up everything!" },
            new Joke { Id = 2, Content = "Why did the scarecrow win an award? Because he was outstanding in his field!" },
            new Joke { Id = 3, Content = "Why don't skeletons fight each other? They don't have the guts." }
        };

        public List<Joke> GetAll() => _jokes;

        public Joke GetRandom()
        {
            var rnd = new Random();
            int index = rnd.Next(_jokes.Count);
            return _jokes[index];
        }

        public void Add(Joke joke)
        {
            joke.Id = _jokes.Max(j => j.Id) + 1;
            _jokes.Add(joke);
        }

        public bool Delete(int id)
        {
            var joke = _jokes.FirstOrDefault(j => j.Id == id);
            if (joke != null)
            {
                _jokes.Remove(joke);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
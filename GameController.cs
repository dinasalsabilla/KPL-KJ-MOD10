using Microsoft.AspNetCore.Mvc;
using Models;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameController : ControllerBase
    {
        // Static list (pengganti database)
        private static List<Game> games = new List<Game>
        {
            new Game
            {
                Id = 1,
                Nama = "Valorant",
                Developer = "Riot Games",
                TahunRilis = 2020,
                Genre = "FPS",
                Rating = 8.5,
                Platform = new List<string> { "PC" },
                Mode = new List<string> { "Multiplayer" },
                IsOnline = true,
                Harga = 0
            },
            new Game
            {
                Id = 2,
                Nama = "GTA V",
                Developer = "Rockstar Games",
                TahunRilis = 2013,
                Genre = "Open World",
                Rating = 9.5,
                Platform = new List<string> { "PC", "PS4", "PS5", "Xbox" },
                Mode = new List<string> { "Singleplayer", "Multiplayer" },
                IsOnline = true,
                Harga = 300000
            },
            new Game
            {
                Id = 3,
                Nama = "The Witcher 3",
                Developer = "CD Projekt Red",
                TahunRilis = 2015,
                Genre = "RPG",
                Rating = 9.7,
                Platform = new List<string> { "PC", "PS4", "PS5", "Xbox", "Switch" },
                Mode = new List<string> { "Singleplayer" },
                IsOnline = false,
                Harga = 250000
            }
        };

        // GET: api/Game
        [HttpGet]
        public ActionResult<IEnumerable<Game>> GetAll()
        {
            return Ok(games);
        }

        // GET: api/Game/{id}
        [HttpGet("{id}")]
        public ActionResult<Game> GetById(int id)
        {
            var game = games.FirstOrDefault(g => g.Id == id);
            if (game == null)
                return NotFound();

            return Ok(game);
        }

        // POST: api/Game
        [HttpPost]
        public ActionResult<Game> Create(Game game)
        {
            games.Add(game);
            return Ok(game);
        }

        // PUT: api/game/{id}
        [HttpPut("{id}")]
        public ActionResult Update(int id, Game updatedGame)
        {
            var index = games.FindIndex(g => g.Id == id);
            if (index == -1)
                return NotFound();

            games[index] = updatedGame;
            return Ok(updatedGame);
        }

        // DELETE: api/Game/{id}
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var game = games.FirstOrDefault(g => g.Id == id);
            if (game == null)
                return NotFound();

            games.Remove(game);
            return Ok(games);
        }
    }
}
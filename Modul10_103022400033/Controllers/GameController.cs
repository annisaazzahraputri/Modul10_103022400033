using Microsoft.AspNetCore.Mvc;
using Modul10_103022400033.Models;

namespace Modul10_103022400033.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   
    public class GameController : ControllerBase
    {
        public static List<Game> permainan = new List<Game>
        {

           new Game("Valorant","Riot Games",2020,"FPS",8.5,"[PC]","[Multiplayer]",true,0),
           new Game("GTA V","Rockstar Games", 2013, "Open World",9.5,"[PC, PS4, PS5, Xbox]","[Singleplayer, Multiplayer]", true,300000),
           new Game( "The Witcher 3","CD Projekt Red",2015,"RPG", 9.7,"[PC, PS4, PS5, Xbox]","[Singleplayer]", false, 250000),
        };

        [HttpGet]
        public ActionResult<List<Game>> GetGames()
        {
            return Ok(permainan);
        }
        [HttpGet]
        [Route("{nama}")]
        public ActionResult<Game> GetGameByName(string nama)
        {
            var game = permainan.FirstOrDefault(g => g.nama.Equals(nama, StringComparison.OrdinalIgnoreCase));
            if (game == null)
            {
                return NotFound($"Game dengan nama '{nama}' tidak ditemukan.");
            }
            return Ok(game);
        }
    }
}

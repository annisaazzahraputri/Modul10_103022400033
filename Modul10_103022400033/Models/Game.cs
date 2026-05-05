using System.Globalization;

namespace Modul10_103022400033.Models
{
    public class Game
    {
        public string nama { get; set; }
        public string developer { get; set; }
        public int tahunRilis { get; set; }
        public string genre { get; set; }
        public double rating { get; set; }
        public string platform { get; set; }
        public string mode { get; set; }
        public bool isOnline { get; set; }
        public int harga { get; set; }
        public Game(string nama, string developer, int tahunRilis, string genre, double rating, string platform, string mode, bool isOnline, int harga)
        {
            nama = nama;
            developer = developer;
            tahunRilis = tahunRilis;
            genre = genre;
            rating = rating;
            platform = platform;
            mode = mode;
            isOnline = isOnline;
            harga = harga;
        }
    }
}

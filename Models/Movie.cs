using MovieApp.Interfaces;
namespace MovieApp.Models
{
    class Movie : Media , IPlayable
    {
        public Genre Genre {get ; set ;}
        public bool Watched {get ; set ;}
        public Movie(string title, int year, Genre genre , bool watched) : base(title, year)
        {
            this.Genre = genre;
            this.Watched = watched;
        }
        public void Play()
        {
            Console.WriteLine($"{Title} filmini acirammm ...");
        }

        public void Stop()
        {
            Console.WriteLine($"{Title} filmi dayandiriram :/");
        }
        //Metodlari qaytardim cunki programda ayri gure yoxlamaqi fikirlese bilmedim :/
        public void MarkAsWatched()
        {
            Watched = true;
        }

        public void MarkAsUnwatched()
        {
            Watched = false;
        }
        //He , burda bool qaytariram void yazmagin yerine :/ Bunu alqoritmlara yazmisdim ovaxt indi yorulmusam dedim kohneden
        public static bool AskWatchedStatus()
        {
            Console.WriteLine("Bu filme baxmisan ? :3 \nSecin : Y / N ?");
            string answer = Console.ReadLine().ToLower();

            if (answer == "y")
            {
                return true;
            }
            else if (answer == "n")
            {
                return false;
            }
            else
            {
                Console.WriteLine("Duzgun cavab verin!");
                return AskWatchedStatus();
            }
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Year: {Year}, Genre: {Genre}, Watched: {Watched}");
        }
    }
}
using System;
using MovieApp.Services;
using MovieApp.Models;

namespace MovieApp
{
    class Program
    {
        static void Main(string[] args)
        {
            MovieManager manager = new MovieManager();

            while (true)
            {
                Console.WriteLine("\n^_^   === MENYU ===   ^_^");
                Console.WriteLine("1. Film elave et ");
                Console.WriteLine("2. Film sil ");
                Console.WriteLine("3. Butun filmleri goster ");
                Console.WriteLine("4. Statusu deyis (Baxmisam/Baxmamisam)");
                Console.WriteLine("5. Filmi baxmaq ");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim edin: ");

                // Bele asan geldi nomreler ile secim etmek
                int choice = Convert.ToInt32(Console.ReadLine());

                // sifir veririkse programi baglayiriq
                if (choice == 0)
                {
                    Console.WriteLine("Proqram dayandirildi.");
                    break;
                }

                Action(choice, manager);
            }
        }

        // Secilmis isi elemekden otru yazilan bir metod , niyede yox , struktur asnlasir
        static void Action(int choosedAction, MovieManager manager)
        {
            switch (choosedAction)
            {
                case 1:
                    manager.AddTitle();
                    break;

                case 2:
                    manager.DeleteTitle();
                    break;

                case 3:
                    manager.ShowTitle();
                    break;

                case 4:
                    ChangeStatus(manager); // Statusu deyismeyi ayri metoda atdim ki rahat olsun oxumaq
                    break;

                case 5:
                    PlayMovie(manager); // Burdada eyni sey
                    break;

                default:
                    Console.WriteLine("Sehv secim, yeniden ccehd edin :(");
                    break;
            }
        }

        // Burda komek istedim cunki qatib qaisdirdim :/
        static void ChangeStatus(MovieManager manager)
        {
            Console.WriteLine("Statusunu deyismek istediyiniz filmin adini yazin: ");
            string title = Console.ReadLine();
            
            Movie foundMovie = null;
            foreach (var item in manager.Movies)
            {
                if (item.Title == title)
                {
                    foundMovie = item;
                    break;
                }
            }

            if (foundMovie != null)
            {
                Console.WriteLine("Secim eleyin : 1 - Baxmisam , 2 - Baxilmamisam");
                int statusChoice = Convert.ToInt32(Console.ReadLine());

                switch (statusChoice)
                {
                    case 1:
                        foundMovie.MarkAsWatched();
                        break;
                    case 2:
                        foundMovie.MarkAsUnwatched();
                        break;
                    default:
                        Console.WriteLine("Yanlis secim :/");
                        break;
                }
                manager.SaveData();
            }
            else
            {
                Console.WriteLine("Film tapilmadi :(");
            }
        }

        // Bilinir ne metodudu
        static void PlayMovie(MovieManager manager)
        {
            Console.WriteLine("Baxmaq istediyiniz filmin adini yazin:");
            string title = Console.ReadLine();

            Movie foundMovie = null;
            foreach (var item in manager.Movies)
            {
                if (item.Title == title)
                {
                    foundMovie = item;
                    break;
                }
            }

            if (foundMovie != null)
            {
                foundMovie.Play();
                Console.WriteLine("Dayandirmaq ucun Enter basin ^_^");
                Console.ReadLine();
                foundMovie.Stop();
            }
            else
            {
                Console.WriteLine("Film tapilmadi.");
            }
        }
    }
}
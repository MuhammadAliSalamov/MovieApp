using MovieApp.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System;

namespace MovieApp.Services
{
    class MovieManager
    {
        private string _dataFilePath = "Data/movie.json";
        public List<Movie> Movies { get; set; }

        public MovieManager()
        {
            Movies = new List<Movie>();
            if (File.Exists(_dataFilePath))
            {
                string json = File.ReadAllText(_dataFilePath);
                Movies = JsonConvert.DeserializeObject<List<Movie>>(json);
                if (Movies == null)
                {
                    Movies = new List<Movie>();
                }
            }
        }

        public void AddTitle()
        {
            Console.WriteLine("Filmin adini yazin: ");
            string title = Console.ReadLine();

            int year = 0;
            bool isValidYear = false;
            while (!isValidYear)
            {
                Console.WriteLine("Filmin buraxildiqi ili yazin: ");
                try
                {
                    year = Convert.ToInt32(Console.ReadLine());
                    isValidYear = true;
                }
                catch
                {
                    Console.WriteLine("reqem daxil edin");
                }
            }
            Console.WriteLine("Filmin janrini yazin: ");
            int genreCount = 0;
            //Burani kecmisik ya yox yadimda deyil amma isletmek olar mence :/
            foreach (var genre in Enum.GetValues<Genre>())
            {
                Console.WriteLine($"{genreCount} - {genre}");
                genreCount++;
            }

            int chosenGenre = 0;
            Genre resultGenre = 0;
            //burani bele eledim ki program getmesin elden nese sehv olanda
            while (chosenGenre == 0)
            {
                try
                {
                    int genreIndex = Convert.ToInt32(Console.ReadLine());

                    if (genreIndex < 0 || genreIndex >= genreCount)
                    {
                        Console.WriteLine("Bele janr yoxdur listde :/");
                    }
                    else
                    {
                        resultGenre = (Genre)genreIndex;
                        chosenGenre = 1;
                    }
                }
                catch
                {
                    Console.WriteLine("yalniz reqem daxil edin!");
                }
            }
            
            bool watched = Movie.AskWatchedStatus();

            Movie newMovie = new Movie(title, year, resultGenre, watched);
            Movies.Add(newMovie);

            SaveData();
            Console.WriteLine("Film elave olundu!");
        }

        public void DeleteTitle()
        {
            Console.WriteLine("Silmek istediyiniz filmin adini yazin: ");
            string titleToDelete = Console.ReadLine();

            Movie foundMovie = null;

            foreach (var item in Movies)
            {
                if (item.Title == titleToDelete)
                {
                    foundMovie = item;
                }
            }

            if (foundMovie != null)
            {
                Movies.Remove(foundMovie);
                SaveData();
                Console.WriteLine("Film silindi :(");
            }
            else
            {
                Console.WriteLine("Bele bir film tapilmadi :(");
            }
        }

        public void ShowTitle()
        {
            foreach (var item in Movies)
            {
                item.DisplayInfo();
            }
        }

        public void SaveData()
        {
            string json = JsonConvert.SerializeObject(Movies, Formatting.Indented);
            
            string folder = "Data";
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllText(_dataFilePath, json);
        }
    }
}
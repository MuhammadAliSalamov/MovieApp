namespace MovieApp.Models
{
    abstract class Media
    {
        public string Title {get ; set ;}
        public int Year {get ; set ;}
        public Media(string title , int year)
        {
            Title = title;
            Year = year;
        }
        public abstract void DisplayInfo();
    }
}
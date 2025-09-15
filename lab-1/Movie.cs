namespace Cinema
{
    public class Movie
    {
        public string Title;
        public int Duration;
        public double Rate;
        public bool IsInTheaters;
        public DateTime ReleaseDate;
        public GenreType Genre;
        public string Director;

        public void DisplaySimple(int number)
        {
            Console.WriteLine($"{number}. {Title} | {Duration} хв | Рейтинг: {Rate} | {(IsInTheaters ? "У прокаті" : "Не в прокаті")} | {ReleaseDate:dd.MM.yyyy} | {Genre} | {Director}");
        }

        public void SetRate(double NewRate)
        {
            Rate = NewRate;
        }

        public void InTheatre(bool status)
        {
            IsInTheaters = status;
        }
    }
}

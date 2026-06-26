namespace Back.Models
{
    public class Materijal
    {
        public int Id {get; set;}
        public string Ime {get; set;} = null!;
        public string Tip {get;set;} = null!;
        public int Godina {get;set;}
        public double Difficulty {get; set;}
        public string? Url {get;set;}
        public int? BrojStrana {get;set;}
        public int? Trajanje {get;set;}
    }
}
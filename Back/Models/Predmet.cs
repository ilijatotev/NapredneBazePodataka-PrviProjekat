namespace Back.Models
{
    public class Predmet
    {
        public int Id {get; set;}
        public string Ime {get; set;} = null!;
        public int Semestar {get;set;}
        public string Tip {get; set;} = null!;
        public int Godina {get;set;}
        public int Espb {get;set;}
        public double? Difficulty {get;set;}
    }
}
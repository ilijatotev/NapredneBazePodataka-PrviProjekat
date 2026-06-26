namespace Back.Models
{
    public class Oblast
    {
        public int Id {get; set;}
        public string Ime {get; set;} = null!;
        public string Opis {get;set;} = null!;
        public double Difficulty {get; set;}
        public double Importance {get;set;}
    }
}
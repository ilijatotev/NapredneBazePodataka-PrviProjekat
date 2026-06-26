namespace Back.Models
{
    public class Student
    {
        public int Id {get; set;}
        public required string BrIndeksa { get; set; }
        public string Ime {get; set;} = null!;
        public int Godina {get;set;}
        public string? Smer{get; set;}
        public string Akreditacija {get;set;} = null!;
        public required string Sifra { get; set; }
    }
}
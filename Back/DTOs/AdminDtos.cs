using System;

namespace Back.DTOs
{

    public class UpisiStudentaDto
    {
        public int StudentId { get; set; }
        public int PredmetId { get; set; }
        public string Godina { get; set; }
    }

    public class EvidentirajRezultatDto
    {
        public int StudentId { get; set; }
        public int IspitId { get; set; }
        public int Bodovi { get; set; }
        public int Ocena { get; set; }
    }
    public class UnesiBodovePODto
    {
        public int StudentId { get; set; }
        public int PoId { get; set; }
        public int Bodovi { get; set; }
    }
    public class BaviSeDto
    {
        public int StudentId { get; set; }
        public int OblastId { get; set; }
        public double OcenaInteresovanje { get; set; }
        public double OcenaRazumevanje { get; set; }
        public DateTime Datum { get; set; }
    }

    public class PokrivaDto
    {
        public int PredmetId { get; set; }
        public int OblastId { get; set; }
        public int Weight { get; set; }
        public bool Required { get; set; }
        public double Dubina { get; set; }
    }

    public class SadrziMaterijalDto
    {
        public int PredmetId { get; set; }
        public int MaterijalId { get; set; }
        public bool Zvanican { get; set; }
        public double Importance { get; set; }
        public int Godina { get; set; }
        public string Akreditacija { get; set; }
    }

    public class NadovezujeSeDto
    {
        public int IdSledeci { get; set; }
        public int IdPrethodni { get; set; }
        public bool Mandatory { get; set; }
        public bool Obnavlja { get; set; }
    }

    public class ObradjujeDto
    {
        public int MaterijalId { get; set; }
        public int OblastId { get; set; }
        public double Dubina { get; set; }
        public int Coverage { get; set; }
    }

    public class PoveziIspitDto
{
    public int IspitId { get; set; }
    public int PredmetId { get; set; }
}

}
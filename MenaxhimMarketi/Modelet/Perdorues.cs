using System;
using System.ComponentModel.DataAnnotations;

namespace MenaxhimMarketi.Modelet
{
    public enum RoliPerdoruesit
    {
        Administrator = 1,
        Operator = 2
    }

    public class Perdorues
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string EmriPlote { get; set; }

        [Required]
        [MaxLength(50)]
        public string EmerPerdoruesi { get; set; }

        [Required]
        [MaxLength(100)]
        public string Fjalekalimi { get; set; }

        public RoliPerdoruesit Roli { get; set; }

        public bool Aktiv { get; set; }

        public DateTime DataKrijimit { get; set; }

        public Perdorues()
        {
            Aktiv = true;
            DataKrijimit = DateTime.Now;
        }
    }
}
using System.ComponentModel.DataAnnotations;

namespace MenaxhimMarketi.Modelet
{
    public class Klient
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string EmriPlote { get; set; }

        [MaxLength(30)]
        public string Telefoni { get; set; }

        [MaxLength(120)]
        public string Email { get; set; }

        [MaxLength(250)]
        public string Adresa { get; set; }

        public bool Aktiv { get; set; }

        public Klient()
        {
            Aktiv = true;
        }
    }
}
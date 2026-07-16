using System.ComponentModel.DataAnnotations;

namespace MenaxhimMarketi.Modelet
{
    public class Furnitor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Emri { get; set; }

        [MaxLength(30)]
        public string Telefoni { get; set; }

        [MaxLength(120)]
        public string Email { get; set; }

        [MaxLength(50)]
        public string Nipt { get; set; }

        [MaxLength(250)]
        public string Adresa { get; set; }

        public bool Aktiv { get; set; }

        public Furnitor()
        {
            Aktiv = true;
        }
    }
}
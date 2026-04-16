using System.ComponentModel.DataAnnotations;

namespace Hotellerie_mostafa.Models.HotellerieModel
{
    public class Appreciation
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nom Personne")]
        public string NomPers { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        public string Commentaire { get; set; }

        public int HotelId { get; set; }

        public Hotel? Hotel { get; set; }

        [Required(ErrorMessage = "La note est obligatoire")]
        public int Note { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace PracticaMVC.Models
{
    public class Contacto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="El nombre es obligatorio")]
        [StringLength(100,ErrorMessage = "Se tiene un maximo de 100 caracteres para nombre")]
        public string? Name { get; set; }


        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato de correo no es valido")]
        [StringLength(100, ErrorMessage = "Se tiene un maximo de 150 caracteres para email")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "El formato de telefono no es valido")]
        [StringLength(50, ErrorMessage = "Se tiene un maximo de 50 caracteres para telefono")]
        public string? Phone { get; set; }

        [StringLength(250, ErrorMessage = "Se tiene un maximo de 50 caracteres para la direccion")]
        public string? Address { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_Misarayme_Medrano_Darwin.Models
{
    public class Vehiculo
    {
        [Display(Name = "Código")]
        public int Id { get; set; }

        [Required(ErrorMessage = "La placa es obligatoria.")]
        [StringLength(10, ErrorMessage = "La placa no debe exceder 10 caracteres.")]
        [Display(Name = "Placa")]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "La marca es obligatoria.")]
        [StringLength(60, ErrorMessage = "La marca no debe exceder 60 caracteres.")]
        [Display(Name = "Marca")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [StringLength(60, ErrorMessage = "El modelo no debe exceder 60 caracteres.")]
        [Display(Name = "Modelo")]
        public string Modelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El año es obligatorio.")]
        [Range(1950, 2027, ErrorMessage = "Ingrese un año válido (entre 1950 y 2027).")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser mayor que cero.")]
        [Display(Name = "Precio por Día")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [RegularExpression("^(Disponible|Reservado|Mantenimiento)$",
            ErrorMessage = "El estado solo puede ser Disponible, Reservado o Mantenimiento.")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Disponible";
    }
}
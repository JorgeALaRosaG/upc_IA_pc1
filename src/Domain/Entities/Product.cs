using System;
using System.ComponentModel.DataAnnotations;

namespace ProductApp.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
    [Display(Name = "Descripción")]
    public string? Description { get; set; }
    
    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    [DataType(DataType.Currency)]
    [Display(Name = "Precio")]
    public decimal Price { get; set; }
    
    [Required(ErrorMessage = "La cantidad es obligatoria")]
    [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativa")]
    [Display(Name = "Cantidad en Stock")]
    public int Stock { get; set; }
    
    [Display(Name = "Categoría")]
    [StringLength(50, ErrorMessage = "La categoría no puede exceder 50 caracteres")]
    public string? Category { get; set; }
    
    [Display(Name = "Fecha de Creación")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    [Display(Name = "Fecha de Actualización")]
    public DateTime? UpdatedAt { get; set; }
    
    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;
}
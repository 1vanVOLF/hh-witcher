using System.ComponentModel.DataAnnotations;

namespace hhWitcher.BusinessLogic.Models;

public class CreateOrderModel
{
    [Required(ErrorMessage = "Заголовок обязателен")]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Range(1, 1000000, ErrorMessage = "Цена должна быть больше 0")]
    public decimal Price { get; set; }

    [Required]
    public string Currency { get; set; } = "Орены";

    [Required]
    public string Location { get; set; } = string.Empty;
}
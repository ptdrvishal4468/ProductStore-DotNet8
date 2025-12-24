using System.ComponentModel.DataAnnotations; // Required for validation

namespace ProductStore.Application.DTOs
{
    public class CreateProductDto
    {
        // 1. Name is mandatory and limited to 100 chars
        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(100, ErrorMessage = "Name can't be longer than 100 chars")]
        public string Name { get; set; } = string.Empty;

        // 2. Price must be between 0.01 and 10,000
        [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10,000")]
        public double Price { get; set; }

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Note: We DO NOT include "Id" here. The user doesn't get to choose the ID!
    }
}
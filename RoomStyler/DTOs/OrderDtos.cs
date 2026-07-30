using System.ComponentModel.DataAnnotations;

namespace RoomStyler.DTOs
{
    public class CartItemDto
    {
        [Required(ErrorMessage = "Product ID is required.")]
        public string ProductId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product Name is required.")]
        public string ProductName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }
    }

    public class CheckoutDto
    {
        [Required(ErrorMessage = "User ID is required.")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Customer name is required.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Shipping address is required.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cart cannot be empty.")]
        [MinLength(1, ErrorMessage = "At least one item is required in the cart.")]
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    }
}
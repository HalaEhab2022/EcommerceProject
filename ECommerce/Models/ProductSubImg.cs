using System.Drawing;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Models
{
    [PrimaryKey(nameof(ProductId), nameof(Img))]
    public class ProductSubImg
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public string Img { get; set; } = string.Empty;
    }
}

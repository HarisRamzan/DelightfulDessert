using DelightfulDessert.Domain.Common;

namespace DelightfulDessert.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public string SKU { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public int? SubCategoryId { get; set; }
    public bool IsActive { get; set; } = true;
    public int ViewCount { get; set; } = 0;

    public virtual Category Category { get; set; } = null!;
    public virtual SubCategory? SubCategory { get; set; }
    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

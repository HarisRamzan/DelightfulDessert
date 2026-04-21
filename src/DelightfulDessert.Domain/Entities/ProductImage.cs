using DelightfulDessert.Domain.Common;

namespace DelightfulDessert.Domain.Entities;

public class ProductImage : BaseEntity
{
    public int ProductId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }

    public virtual Product Product { get; set; } = null!;
}

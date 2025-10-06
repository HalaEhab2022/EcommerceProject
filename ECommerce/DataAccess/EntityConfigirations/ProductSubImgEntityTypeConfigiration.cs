using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.DataAccess.EntityConfigirations
{
    public class ProductSubImgEntityTypeConfigiration : IEntityTypeConfiguration<ProductSubImg>
    {
        public void Configure(EntityTypeBuilder<ProductSubImg> builder)
        {
            builder.HasKey(e => new { e.ProductId, e.Img });
        }
    }
}

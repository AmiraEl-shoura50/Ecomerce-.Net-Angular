using System.ComponentModel.DataAnnotations.Schema;

namespace Ecomerce.core.Entity.Product
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }

        public decimal Price { get; set; }

        public virtual List<Photo> Photos { get; set; }

        public int CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; } //i use virtual to enable lazy loading, which means the category will only be loaded from the database when it's accessed for the first time.

    }
}

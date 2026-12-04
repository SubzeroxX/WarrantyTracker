using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Models
{
    [Table("ProductImages")]
    public class ProductImage
    {
        [property: PrimaryKey]
        [property: AutoIncrement]
        public int Id { get; set; }
        [Indexed]
        public int ProductId { get; set; }
        [Indexed]
        public int ImageId { get; set; }
    }
}

using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Models
{
    [Table("ProductImages")]
    internal class ProductImage
    {
        [Indexed]
        public int ProductId { get; set; }
        [Indexed]
        public int ImageId { get; set; }
    }
}

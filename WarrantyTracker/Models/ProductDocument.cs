using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Models
{
    [Table("ProductDocuments")]
    internal class ProductDocument
    {
        [Indexed]
        public int ProductId { get; set; }
        [Indexed]
        public int DocumentId { get; set; }
    }
}

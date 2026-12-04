using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Models
{
    [Table("ProductDocuments")]
    public class ProductDocument
    {
        [property: PrimaryKey]
        [property: AutoIncrement]
        public int Id { get; set; }
        [Indexed]
        public int ProductId { get; set;}
        [Indexed]
        public int DocumentId { get; set; }
    }
}

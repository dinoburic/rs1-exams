using Market.Domain.Common;
using Market.Domain.Entities.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Domain.Entities.Fakture
{
    public class FakturaItemsEntity : BaseEntity
    {
        public int FakturaId { get; set; }
        public FakturaEntity Faktura { get; set; }
        public string ProductName { get; set; }
        public int ProductId { get; set; }
        public ProductEntity Product { get; set; }
        public int ProductCategoryId { get; set; }
        public ProductCategoryEntity ProductCategory { get; set; }
        public int Quantity { get; set; }
    }
}

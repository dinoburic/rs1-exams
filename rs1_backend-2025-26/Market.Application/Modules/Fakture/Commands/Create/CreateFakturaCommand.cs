using Market.Domain.Entities.Fakture;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Fakture.Commands.Create
{
    public class CreateFakturaCommand : IRequest<int>
    {
        public string BrojRacuna { get; set; }
        public FakturaTip Tip { get; set; }
        public string? Note { get; set; }

        public List<CreateFakturaCommandItem>? Items { get; set; } = new List<CreateFakturaCommandItem>();
    }

    public class CreateFakturaCommandItem
    {
        public string ProductName { get; set; }
        public int ProductCategoryId { get; set; }
        public int Quantity { get; set; }
    }
}

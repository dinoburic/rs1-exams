using Market.Domain.Entities.Fakture;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Fakture.Commands.Update
{
    public class UpdateFakturaCommand : IRequest<int>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string? Note { get; set; }
        public string BrojRacuna { get; set; }
        public required FakturaTip Tip { get; init; }

        public List<UpdateFakturaCommandItem> Items { get; set; } = [];
    }

    public class UpdateFakturaCommandItem
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int ProductId { get; set; }
        public int ProductCategoryId { get; set; }
        public int Quantity { get; set; }
    }
}

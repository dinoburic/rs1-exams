using Market.Domain.Entities.Fakture;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Fakture.Queries.GetById
{
    public class GetFakturaByIdQueryDto
    {
        public required int Id { get; init; }
        public required string BrojRacuna { get; init; }
        public required string Note { get; init; }
        public required FakturaTip Tip { get; init; }
        public required DateTime DatumKreiranja { get; init; }
        public required int BrojStavki { get; init; }
        public List<GetFakturaByIdCommandItem>? Items { get; set; } = new List<GetFakturaByIdCommandItem>();
    }

    public class GetFakturaByIdCommandItem
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public int ProductId { get; set; }
        public int ProductCategoryId { get; set; }
        public int Quantity { get; set; }
    }
}

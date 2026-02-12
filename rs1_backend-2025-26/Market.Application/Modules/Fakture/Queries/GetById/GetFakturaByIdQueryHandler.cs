using Market.Application.Modules.Sales.Orders.Queries.GetById;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Fakture.Queries.GetById
{
    public class GetFakturaByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
        : IRequestHandler<GetFakturaByIdQuery, GetFakturaByIdQueryDto>
    {

        public async Task<GetFakturaByIdQueryDto> Handle(GetFakturaByIdQuery request, CancellationToken ct)
        {
            var q = ctx.Fakture.Include(x=>x.Items)
                .Where(c => c.Id == request.Id);

           

            var dto = await q.OrderBy(x => x.CreatedAtUtc)
                .Select(x => new GetFakturaByIdQueryDto
                {
                    Id = x.Id,
                    BrojRacuna = x.BrojRacuna,
                    Tip = x.Tip,
                    DatumKreiranja = x.CreatedAtUtc,
                    BrojStavki=x.Items.Count,
                    Note=x.Napomena,
                    //"x.Items" ili "ctx.OrderItems.Where(x => x.OrderId == x.Id)"
                    Items = x.Items.Select(i => new GetFakturaByIdCommandItem
                    {
                        Id = i.Id,
                        ProductName = i.ProductName,
                        ProductCategoryId = i.ProductCategoryId,
                        Quantity = i.Quantity,
                        ProductId = i.ProductId

                    }).ToList()
                }).FirstOrDefaultAsync(ct);

            if (dto == null)
            {
                throw new MarketNotFoundException($"Faktura with Id {request.Id} not found.");
            }

            return dto;
        }
    }
}

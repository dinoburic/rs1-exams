using Market.Application.Modules.Sales.Orders.Queries.GetById;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Fakture.Queries.GetById
{
    public class GetFakturaByIdQuery : IRequest<GetFakturaByIdQueryDto>
    {
        public int Id { get; set; }
    }
}

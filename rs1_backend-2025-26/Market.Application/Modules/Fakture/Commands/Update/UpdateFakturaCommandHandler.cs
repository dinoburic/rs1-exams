using Market.Application.Modules.Sales.Orders.Commands.Update;
using Market.Domain.Entities.Fakture;
using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Fakture.Commands.Update
{
    public class UpdateFakturaCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateFakturaCommand, int>
    {
        public async Task<int> Handle(UpdateFakturaCommand request, CancellationToken ct)
        {
            #region Querying existing order and set basic properties
            var q = ctx.Fakture
                .Where(x => x.Id == request.Id);

           
            var order = await q
                .FirstOrDefaultAsync(ct);

            if (order is null)
                throw new MarketNotFoundException($"Orders (ID={request.Id}) nije pronađen.");

       
            order.BrojRacuna = request.BrojRacuna;
            order.Tip = request.Tip;
            order.ModifiedAtUtc = DateTime.UtcNow;
            order.Napomena = request.Note;
            #endregion

            #region Query existing order items

            List<FakturaItemsEntity> exisingOrderItems = await ctx.FakturaItems
                       .Where(oi => oi.FakturaId == order.Id)
                       //.AsNoTracking() // ne smije biti AsNoTracking jer želimo update orderItema
                       .ToListAsync(ct); //<--- prihvatljivo za peformanse: jedan (1) sql upit za sve iteme

            Dictionary<int, FakturaItemsEntity> exisingOrderItemsMap = exisingOrderItems.ToDictionary(x => x.Id); //mapa postojecih itema po ID-u

            #endregion

            #region Delete order items items that are not in the API request
            //todo: brisanje starih itema

            var itemsToDelete = exisingOrderItems
                .Where(oi => request.Items.All(ri => ri.Id != oi.Id))
                .ToList();

            ctx.FakturaItems.RemoveRange(itemsToDelete);

            #endregion

            #region Check if all items are deleted - auto cancel

            // Ako nema stavki u request-u, automatski prebaci na Cancelled status
        

            #endregion

            #region Load products from database and prepare a map
            // pokupiti sve id-ove proizvoda koji se naručuju
            List<int> productNames = request.Items.Select(ri => ri.ProductId).ToList(); // ne treba hashset jer filter se radi u bazi
          
            
            List<ProductEntity> products = await ctx.Products
                .Where(p => productNames.Contains(p.Id)) //<-- dorada nakon nastave za poboljsanje performansi: filtrirati samo proizvode koji su u request.Items
                .AsNoTracking()
                .ToListAsync(ct);

            Dictionary<int, ProductEntity> productsMap = products.ToDictionary(x => x.Id);
            #endregion

            #region Querying existing or create order items and calculate totals

        
            foreach (var item in request.Items)
            {
                ProductEntity? product = productsMap.GetValueOrDefault(item.ProductId); //<--- bolja performansa O(n) jer koristi dictionary

                if (product is null)
                {
                    var newProduct = new ProductEntity
                    {
                        Name = item.ProductName,
                        CategoryId = item.ProductCategoryId,
                        IsEnabled = true
                    };
                    product = newProduct;
                    
                    ctx.Products.Add(newProduct);
                }

                if (product.IsEnabled == false)
                {
                    throw new ValidationException($"Product {product.Name} is disabled.");
                }

                FakturaItemsEntity? orderItem = null;

                //jel insert
                if (item.Id == 0)
                {
                    // insert logic
                    orderItem = new FakturaItemsEntity
                    {
                        Faktura = order,
                        FakturaId=order.Id,
                        ProductName = item.ProductName,
                        ProductCategoryId = product.CategoryId,
                        Product =product  ,
                        Quantity = item.Quantity

                    };

                    ctx.FakturaItems.Add(orderItem);
                }
                else
                {
                    //update logic

                    //orderItem = orderItems
                    //    .Where(oi => oi.Id == item.Id) // ovo je O(n2)
                    //    .FirstOrDefault(); //<--- nije kriticno za peformanse: ovo nije sql upit !!

                    orderItem = exisingOrderItemsMap.GetValueOrDefault(item.Id); //<--- bolja performansa O(1) jer koristi dictionary

                    if (orderItem is null)
                    {
                        throw new ValidationException($"Faktura item (ID={item.Id}) not found in faktura (ID={order.Id}).");
                    }

                    //orderItem.OrderId = order.Id; // ne moze se menjati
                    orderItem.ProductName = item.ProductName;//todo: dozvoliti menjanje proizvoda?
                    orderItem.Quantity = item.Quantity;
                    orderItem.ProductCategoryId = item.ProductCategoryId;
                    
                }

              
            }
            #endregion

            await ctx.SaveChangesAsync(ct);

            return order.Id;
        }
       
    }

}

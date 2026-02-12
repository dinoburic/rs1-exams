using Market.Application.Modules.Sales.Orders.Commands.Create;
using Market.Domain.Entities.Fakture;
using Market.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.Application.Modules.Fakture.Commands.Create
{
    internal class CreateFakturaCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateFakturaCommand, int>
    {
        public async Task<int> Handle(CreateFakturaCommand request, CancellationToken ct)
        {
            #region Create order and set basic properties
            var order = new FakturaEntity
            {
                BrojRacuna = request.BrojRacuna,
                Tip = request.Tip,
                Napomena = request.Note ?? ""
            };
            ctx.Fakture.Add(order);
            #endregion


            var count = 0;

            foreach (var item in request.Items)
            {
                ProductEntity proizvodZaVezivanje= new ProductEntity();
                if (request.Tip == FakturaTip.Ulazna)
                {
                    ProductEntity product = await ctx.Products.Where(i => i.Name.ToLower() == item.ProductName.ToLower() && i.CategoryId == item.ProductCategoryId).FirstOrDefaultAsync(ct); //<--- bolja performansa O(n) jer koristi dictionary
                    
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity;
                    }
                    else
                    {
                        var newProduct = new ProductEntity
                        {
                            Name = item.ProductName,
                            CategoryId = item.ProductCategoryId,
                            StockQuantity = item.Quantity,
                            Description = "Kreirano putem ulazne fakture",
                            IsEnabled = false
                        };
                        
                        ctx.Products.Add(newProduct);
                        proizvodZaVezivanje = newProduct;
                    }
                }
                else
                {
                    ProductEntity product = await ctx.Products.Where(i => i.Name.ToLower() == item.ProductName.ToLower() && i.CategoryId == item.ProductCategoryId).FirstOrDefaultAsync(ct); //<--- bolja performansa O(n) jer koristi dictionary
                    
                    if (product != null)
                    {
                        if (product.StockQuantity < item.Quantity)
                        {
                            throw new ValidationException($"Not enough stock for product {product.Name}. Available: {product.StockQuantity}, requested: {item.Quantity}.");
                        }
                        else if (product.StockQuantity == item.Quantity)
                        {
                            product.IsEnabled = false;
                            product.StockQuantity = 0;
                        }
                        else
                            product.StockQuantity -= item.Quantity;
                    }
                    else
                    {
                        throw new ValidationException("Product does not exist");
                    }
                    proizvodZaVezivanje = product;
                }
                var fakturaItem = new FakturaItemsEntity
                {
                    Faktura = order,
                    ProductName = item.ProductName,
                    ProductCategoryId = item.ProductCategoryId,
                    Quantity = item.Quantity,
                    ProductId=proizvodZaVezivanje.Id,
                    Product=proizvodZaVezivanje
                };
                count++;
                ctx.FakturaItems.Add(fakturaItem);
            }
            order.BrojStavki = count;

            await ctx.SaveChangesAsync(ct);

            return order.Id;
        }

    }
}

using ClientManagementAPI.CQRSProducts.Commands;
using ClientManagementAPI.Data;
using ClientManagementAPI.Models;
using MediatR;

namespace ClientManagementAPI_My.CQRSProducts.Commands.CommandsHendler
{
    public class UpdateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public UpdateProductCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<int> Handle(CreateProductCommand request,CancellationToken cancellationToken) 
        {
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync(cancellationToken);

            return product.Id;
        }
    }
}

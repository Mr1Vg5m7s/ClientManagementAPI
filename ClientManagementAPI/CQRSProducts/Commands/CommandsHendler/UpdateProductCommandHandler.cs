using ClientManagementAPI.CQRSProducts.Commands;
using ClientManagementAPI.Data;
using MediatR;

namespace ClientManagementAPI.CQRS.Commands.CommandsHendler
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public UpdateProductCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        async public Task<int> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == request.Id);
            if (product == null)
            {
                throw new KeyNotFoundException(
                  $"Client with ID {request.Id} not found.");
            }

            product.Name = request.Name;
            product.Price = request.Price;

            await _context.SaveChangesAsync(cancellationToken);

            return product.Id;
        }
    }
}

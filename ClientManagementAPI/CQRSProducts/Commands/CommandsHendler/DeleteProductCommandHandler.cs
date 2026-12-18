using ClientManagementAPI.CQRSProducts.Commands;
using ClientManagementAPI.Data;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClientManagementAPI_My.CQRSProducts.Commands.CommandsHendler
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public DeleteProductCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }
        public Task<int> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product =_context.Products.FirstOrDefault(x => x.Id == request.id);

            if (product == null)
            {
                throw new KeyNotFoundException(
                    $"Client with ID {request.id} not found.");
            }

            return Task.FromResult(product.Id);

        }
    }
}

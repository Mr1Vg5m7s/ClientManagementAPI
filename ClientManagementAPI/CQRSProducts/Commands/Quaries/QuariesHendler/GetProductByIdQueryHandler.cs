using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ProductDTO;
using ClientManagementAPI.Repository;
using MediatR;

namespace ClientManagementAPI_My.CQRSProducts.Commands.Quaries.QuariesHendler
{
   public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductResponseDto>
    {
        private readonly ApplicationDbContext _context; 
        private readonly ProductsRepository _repository;

        public GetProductByIdQueryHandler(ApplicationDbContext context, 
            ProductsRepository repository)
        {
            _context = context;
            _repository = repository;
        }
        public async Task<ProductResponseDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.id);
            if (product == null)
            {
                throw new KeyNotFoundException(
                    $"Client with ID {request.id} not found.");
            }
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };
        }
    }
}

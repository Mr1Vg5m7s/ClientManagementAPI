using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.ProductDTO;
using ClientManagementAPI.Repository;
using MediatR;

namespace ClientManagementAPI_My.CQRSProducts.Commands.Quaries.QuariesHendler
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<ProductResponseDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly ProductsRepository _repository;


        public GetAllProductsQueryHandler(ApplicationDbContext context, ProductsRepository repository)
        {
            _context = context;
            _repository = repository;
        }

        public async Task<List<ProductResponseDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _repository.GetAllAsync();
            return products.Select(p => new ProductResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            }).ToList();
        }
    }
}

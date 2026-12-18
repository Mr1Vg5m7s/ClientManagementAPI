using ClientManagementAPI.DTO.ProductDTO;
using MediatR;

namespace ClientManagementAPI_My.CQRSProducts.Commands.Quaries
{
    public record GetAllProductsQuery : IRequest<List<ProductResponseDto>>
    {
    }
}

using MediatR;

namespace ClientManagementAPI.CQRSProducts.Commands
{
    public class CreateProductCommand : IRequest<int>
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

    }
}

using MediatR;

namespace ClientManagementAPI.CQRSProducts.Commands
{
    public class DeleteProductCommand : IRequest<int>
    {
        public int id { get; set; }
    }
}

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.ProductVideos
{
    public class GetProductVideoQueryHandler : IRequestHandler<GetProductVideoQuery, OperationResult<ProductVideoDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProductVideoQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<ProductVideoDto>> Handle(GetProductVideoQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<ProductVideoDto>();

            response.Value = await _unitOfWork.ProductVideos.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new ProductVideoDto
                {
                    Id = x.Id,
                    ProductId = x.ProductId,
                    ProductName = _unitOfWork.Products.Query().Where(t => t.Id == x.ProductId).Select(t => t.Name).FirstOrDefault(),
                    Url = x.Url,
                    Title = x.Title,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}

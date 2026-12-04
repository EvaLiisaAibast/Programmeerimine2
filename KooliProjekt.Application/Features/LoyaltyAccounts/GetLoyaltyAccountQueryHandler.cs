using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.LoyaltyAccounts
{
    public class GetLoyaltyAccountQueryHandler : IRequestHandler<GetLoyaltyAccountQuery, OperationResult<LoyaltyAccountDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetLoyaltyAccountQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<LoyaltyAccountDto>> Handle(GetLoyaltyAccountQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<LoyaltyAccountDto>();

            response.Value = await _unitOfWork.LoyaltyAccounts.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id)
                .Select(x => new LoyaltyAccountDto
                {
                    Id = x.Id,
                    CustomerId = x.CustomerId,
                    CustomerName = _unitOfWork.Customers.Query().Where(t => t.Id == x.CustomerId).Select(t => t.FirstName + " " + t.LastName).FirstOrDefault(),
                    Balance = x.Balance,
                    CreatedAt = x.CreatedAt,
                })
                .FirstOrDefaultAsync(cancellationToken);

            return response;
        }
    }
}

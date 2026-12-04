using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, OperationResult<int>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegisterCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<int>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<int>();

            var email = request.Email.Trim().ToLowerInvariant();

            var emailTaken = await _unitOfWork.Customers.Query()
                .AnyAsync(x => x.Email == email, cancellationToken);

            if (emailTaken)
            {
                return response.AddError("Selle e-posti aadressiga klient on juba olemas.");
            }

            var userNameTaken = await _unitOfWork.Users.Query()
                .AnyAsync(x => x.UserName == email, cancellationToken);

            if (userNameTaken)
            {
                return response.AddError("See kasutajanimi on juba kasutusel.");
            }

            var passwordHash = PasswordHelper.Hash(request.Password);
            var now = DateTime.UtcNow;

            var customer = new Customer
            {
                Email = email,
                PasswordHash = passwordHash,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Phone = request.Phone,
                Status = "Aktiivne",
                CreatedAt = now,
                LastLogin = now
            };

            _unitOfWork.Customers.Add(customer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var user = new User
            {
                UserName = email,
                PasswordHash = passwordHash,
                IsAdmin = false,
                CustomerId = customer.Id
            };

            _unitOfWork.Users.Add(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            response.Value = customer.Id;

            return response;
        }
    }
}

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Features.Public.Dtos;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicProductQueryHandler : IRequestHandler<GetPublicProductQuery, OperationResult<PublicProductDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetPublicProductQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<PublicProductDto>> Handle(GetPublicProductQuery request, CancellationToken cancellationToken)
        {
            var response = new OperationResult<PublicProductDto>();

            var product = await _unitOfWork.Products.Query()
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.Status == "Active")
                .Select(x => new PublicProductDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    CategoryName = _unitOfWork.Categories.Query().Where(t => t.Id == x.CategoryId).Select(t => t.Name).FirstOrDefault(),
                    BrandName = _unitOfWork.Brands.Query().Where(t => t.Id == x.BrandId).Select(t => t.Name).FirstOrDefault(),
                    Price = x.Price,
                    ImageUrl = x.ImageUrl,
                    Variants = _unitOfWork.ProductVariants.Query()
                        .Where(v => v.ProductId == x.Id && v.Status == "Active")
                        .OrderBy(v => v.Id)
                        .Select(v => new PublicProductVariantDto
                        {
                            Id = v.Id,
                            ProductCode = v.ProductCode,
                            Price = v.Price,
                            AvailableQuantity = _unitOfWork.StockLevels.Query()
                                .Where(s => s.VariantId == v.Id)
                                .Sum(s => (int?)s.Quantity) ?? 0
                        })
                        .ToList(),
                    Images = _unitOfWork.ProductImages.Query()
                        .Where(i => i.ProductId == x.Id)
                        .OrderBy(i => i.SortOrder)
                        .Select(i => new PublicProductImageDto
                        {
                            Id = i.Id,
                            Url = i.Url,
                            AltText = i.AltText,
                            IsMain = i.IsMain
                        })
                        .ToList(),
                    Reviews = _unitOfWork.Reviews.Query()
                        .Where(r => r.ProductId == x.Id && r.Status == "Kinnitatud")
                        .OrderByDescending(r => r.CreatedAt)
                        .Select(r => new PublicReviewDto
                        {
                            Id = r.Id,
                            Rating = r.Rating,
                            Title = r.Title,
                            Content = r.Content,
                            CreatedAt = r.CreatedAt,
                            AuthorName = _unitOfWork.Customers.Query()
                                .Where(c => c.Id == r.CustomerId)
                                .Select(c => c.FirstName + " " + c.LastName)
                                .FirstOrDefault()
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (product == null)
            {
                return response;
            }

            product.ReviewCount = product.Reviews.Count;
            product.AverageRating = product.ReviewCount == 0
                ? 0
                : Math.Round(product.Reviews.Average(x => (decimal)x.Rating), 1);

            response.Value = product;

            return response;
        }
    }
}

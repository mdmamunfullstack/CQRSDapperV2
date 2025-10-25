using CQRSDapperV2.Features.Products;
using Dapper;
using MediatR;
using System.Data;

namespace CQRSDapperV2.Features.Products.Queries
{
    public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;

    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        private readonly IDbConnection _db;
        public GetProductByIdHandler(IDbConnection db) => _db = db;

        public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var sql = "SELECT Id, Name, Description, Price, CategoryId FROM Products WHERE Id = @Id";
            var p = await _db.QuerySingleOrDefaultAsync<ProductDto>(sql, new { request.Id });
            return p;
        }
    }

}

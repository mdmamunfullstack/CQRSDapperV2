using Dapper;
using MediatR;
using System.Data;

namespace CQRSDapperV2.Features.Products.Queries
{
    public record GetProductsQuery() : IRequest<IEnumerable<ProductDto>>;

    public class GetProductsHandler : IRequestHandler<GetProductsQuery, IEnumerable<ProductDto>>
    {
        private readonly IDbConnection _db;
        public GetProductsHandler(IDbConnection db) => _db = db;

        public async Task<IEnumerable<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var sql = "SELECT Id, Name, Description, Price, CategoryId FROM Products";
            var list = await _db.QueryAsync<ProductDto>(sql);
            return list;
        }
    }

}

using Dapper;
using MediatR;
using System.Data;

namespace CQRSDapperV2.Features.Products.Commands
{
    public record CreateProductCommand(string Name, string? Description, decimal Price, int? CategoryId) : IRequest<int>; // returns created Id


    public class CreateProductHandler : IRequestHandler<CreateProductCommand, int>
    {
        private readonly IDbConnection _db;
        public CreateProductHandler(IDbConnection db) => _db = db;

        public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var sql = @"
            INSERT INTO Products (Name, Description, Price, CategoryId)
            VALUES (@Name, @Description, @Price, @CategoryId);
            SELECT CAST(SCOPE_IDENTITY() as int);
        ";

            var id = await _db.QuerySingleAsync<int>(sql, request);
            return id;
        }
    }
}

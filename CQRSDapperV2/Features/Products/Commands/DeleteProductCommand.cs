using Dapper;
using MediatR;
using System.Data;

namespace CQRSDapperV2.Features.Products.Commands
{
    public record DeleteProductCommand(int Id) : IRequest<int>;

    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, int>
    {
        private readonly IDbConnection _db;
        public DeleteProductHandler(IDbConnection db) => _db = db;

        public async Task<int> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var sql = "DELETE FROM Products WHERE Id = @Id";
            var affected = await _db.ExecuteAsync(sql, request);
            return affected;
        }
    }
}

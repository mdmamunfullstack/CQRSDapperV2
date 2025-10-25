using Dapper;
using MediatR;
using System.Data;

namespace CQRSDapperV2.Features.Categories
{
    public record CreateCategoryCommand(string Name) : IRequest<int>;

    public class CreateCategoryHandler : IRequestHandler<CreateCategoryCommand, int>
    {
        private readonly IDbConnection _db;
        public CreateCategoryHandler(IDbConnection db) => _db = db;

        public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var sql = @"INSERT INTO Categories (Name) VALUES (@Name); SELECT CAST(SCOPE_IDENTITY() as int);";
            return await _db.QuerySingleAsync<int>(sql, request);
        }
    }

}

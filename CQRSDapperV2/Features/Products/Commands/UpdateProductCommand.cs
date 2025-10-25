using Dapper;
using MediatR;
using System.Data;

namespace CQRSDapperV2.Features.Products.Commands
{
    public record UpdateProductCommand(int Id, string Name, string? Description, decimal Price, int? CategoryId) : IRequest<int>;

    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, int>
    {
        private readonly IDbConnection _db;
        public UpdateProductHandler(IDbConnection db) => _db = db;

        public async Task<int> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var sql = @"UPDATE Products SET Name=@Name, Description=@Description, Price=@Price, CategoryId=@CategoryId WHERE Id=@Id";
            var id = await _db.QuerySingleAsync<int>(sql, request);
            return id;
        }


    }
    

}

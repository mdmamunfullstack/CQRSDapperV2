namespace CQRSDapperV2.Features.Products
{
    public record ProductDto(int Id, string Name, string? Description, decimal Price, int? CategoryId);
}

namespace Application.Products;

public record ProductDto
(
    int Id,
    string Name,
    string SKU,
    int CategoryId,
    string CategoryName,
    int SupplierId,
    string SupplierName,
    int ReorderThreshold,
    decimal UnitPrice
);
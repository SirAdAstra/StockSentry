namespace Application.Products;

public record CreateProductRequest(string Name, string SKU, int CategoryId, int SupplierId, int ReorderThreshold, decimal UnitPrice);
public record UpdateProductRequest(string Name, string SKU, int CategoryId, int SupplierId, int ReorderThreshold, decimal UnitPrice);
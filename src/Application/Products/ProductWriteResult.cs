namespace Application.Products;

public enum ProductWriteStatus
{
    Success,
    NotFound,
    CategoryNotFound,
    SupplierNotFound,
    SkuTaken
}

public record ProductWriteResult(ProductWriteStatus Status, ProductDto? Product = null);
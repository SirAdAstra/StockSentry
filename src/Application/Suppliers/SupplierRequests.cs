namespace Application.Suppliers;

public record CreateSupplierRequest(string Name, string ContactEmail, string Phone);
public record UpdateSupplierRequest(string Name, string ContactEmail, string Phone);
namespace Application.Warehouses;

public record CreateWarehouseRequest(string Name, string Location);
public record UpdateWarehouseRequest(string Name, string Location);
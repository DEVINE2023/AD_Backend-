using Microsoft.EntityFrameworkCore;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerResponseDto> CreateCustomerAsync(CustomerCreateDto dto)
    {
        // Check for duplicate phone (since you don't have unique email constraint)
        if (await _context.Customers.AnyAsync(c => c.Phone == dto.Phone))
            throw new InvalidOperationException("A customer with this phone number already exists.");

        var customer = new Customer
        {
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            Address = dto.Address,
            RegistrationDate = DateTime.UtcNow,
            Vehicles = new List<Vehicle>
            {
                new()
                {
                    Make = dto.Vehicle.Make,
                    Model = dto.Vehicle.Model,
                    Year = dto.Vehicle.Year,
                    LicensePlate = dto.Vehicle.LicensePlate,
                    VIN = dto.Vehicle.VIN
                }
            }
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return await GetCustomerByIdAsync(customer.Id);
    }

    public async Task<CustomerResponseDto> GetCustomerByIdAsync(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Vehicles)
                .ThenInclude(v => v.ServiceHistories)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
            throw new KeyNotFoundException($"Customer with ID {id} not found");

        return MapToResponseDto(customer);
    }

    public async Task<List<CustomerResponseDto>> SearchCustomersAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<CustomerResponseDto>();

        var lowerQuery = query.ToLower().Trim();

        var customers = await _context.Customers
            .Include(c => c.Vehicles)
                .ThenInclude(v => v.ServiceHistories)
            .Where(c =>
                c.Name.ToLower().Contains(lowerQuery) ||
                (c.Email != null && c.Email.ToLower().Contains(lowerQuery)) ||
                c.Phone.Contains(lowerQuery) ||
                c.Vehicles.Any(v =>
                    v.Make.ToLower().Contains(lowerQuery) ||
                    v.Model.ToLower().Contains(lowerQuery) ||
                    v.LicensePlate.ToLower().Contains(lowerQuery)))
            .ToListAsync();

        return customers.Select(MapToResponseDto).ToList();
    }

    // Private helper: Entity → DTO (matches your model structure)
    private CustomerResponseDto MapToResponseDto(Customer c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Phone = c.Phone,
        Email = c.Email,
        Address = c.Address,
        RegistrationDate = c.RegistrationDate,
        Vehicles = c.Vehicles.Select(v => new VehicleDto
        {
            Id = v.Id,
            Make = v.Make,
            Model = v.Model,
            Year = v.Year,
            LicensePlate = v.LicensePlate,
            VIN = v.VIN,
            ServiceHistories = v.ServiceHistories
                .OrderBy(sh => sh.ServiceDate)
                .Select(sh => new ServiceHistoryDto
                {
                    Id = sh.Id,
                    ServiceDate = sh.ServiceDate,
                    Description = sh.Description,
                    Cost = sh.Cost,
                    Status = sh.Status
                }).ToList()
        }).ToList()
    };
}
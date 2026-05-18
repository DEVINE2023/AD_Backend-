using System.ComponentModel.DataAnnotations;

public class CustomerCreateDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone is required")]
    [Phone(ErrorMessage = "Invalid phone format")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? Email { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    // Vehicle is required during registration
    [Required(ErrorMessage = "Vehicle information is required")]
    public VehicleCreateDto Vehicle { get; set; } = new();
}

public class VehicleCreateDto
{
    [Required(ErrorMessage = "Make is required")]
    [StringLength(100)]
    public string Make { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model is required")]
    [StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year is required")]
    [Range(1900, 2030, ErrorMessage = "Invalid year")]
    public int Year { get; set; }

    [Required(ErrorMessage = "License plate is required")]
    [StringLength(20)]
    public string LicensePlate { get; set; } = string.Empty;

    public string? VIN { get; set; } // Optional
}
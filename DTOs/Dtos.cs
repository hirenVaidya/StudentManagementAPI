namespace StudentManagementAPI.DTOs;

public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token, string Name, string Email);

public record StudentRequest(
    string Name,
    string Email,
    string Phone
);

public record StudentResponse(
    int Id,
    string Name,
    string Email,
    string Phone,
    int CreatedBy,
    string CreatedByName,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

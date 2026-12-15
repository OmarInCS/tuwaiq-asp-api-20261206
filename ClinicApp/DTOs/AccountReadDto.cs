using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.DTOs;

public class AccountReadDto
{
    public string Id { get; set; } = null!;

    [EmailAddress]
    public string Email { get; set; } = null!;
    
    public string Username { get; set; } = null!;

    public AccountTokenDto? AccessToken { get; set; }
}

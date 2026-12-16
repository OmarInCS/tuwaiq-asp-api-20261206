using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.DTOs;

public class AccountCreateDto
{
    [EmailAddress]
    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = null!;

    [RegularExpression("05[0-9]{8}")]
    public string PhoneNumber { get; set; } = null!;
}

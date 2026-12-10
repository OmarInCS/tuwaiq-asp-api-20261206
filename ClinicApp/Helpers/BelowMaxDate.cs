using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace ClinicApp.Helpers;

public class BelowMaxDate : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not DateTime scheduledAt)
            return ValidationResult.Success;

        var options = validationContext.GetService<IOptionsMonitor<AppointmentRulesOptions>>();

        if (options is not IOptionsMonitor<AppointmentRulesOptions>)
            throw new InvalidOperationException("Appointment rules are missing.");

        var rules = options.CurrentValue;
        if (scheduledAt > rules.MaxAdvanceDate)
            return new ValidationResult($"Schedule date can't be after date {rules.MaxAdvanceDate}");


        return ValidationResult.Success;
    }
    
}

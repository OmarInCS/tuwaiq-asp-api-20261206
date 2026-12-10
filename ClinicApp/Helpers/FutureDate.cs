using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicApp.Helpers;

public class FutureDate : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is not DateTime scheduledAt)
            return true;

        if (scheduledAt < DateTime.Now)
            return false;

        return true;
    }
}

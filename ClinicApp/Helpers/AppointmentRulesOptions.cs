using System;

namespace ClinicApp.Helpers;

public class AppointmentRulesOptions
{
    public const string SectionName = "AppointmentRules";
    public int MaxAdvanceDays { get; set; }

    public DateTime MaxAdvanceDate => DateTime.Now.AddDays(MaxAdvanceDays);
}

using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public DateOnly? BirthOfDate { get; set; }
    public string? Nationality { get; set; }
}

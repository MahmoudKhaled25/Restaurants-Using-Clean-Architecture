using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurants.Application.User;

public record CurrentUser(string Id,string Email,IEnumerable<string> Roles)
{
    public bool IsInRoles(string role) => Roles.Contains(role); 

}

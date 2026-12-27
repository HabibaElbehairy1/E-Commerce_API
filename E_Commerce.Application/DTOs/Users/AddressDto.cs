using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.DTOs.Users
{
    public record AddressDto(
        string FirstName,
        string LastName,
        string Street,
        string City,
        string Country
    );
}

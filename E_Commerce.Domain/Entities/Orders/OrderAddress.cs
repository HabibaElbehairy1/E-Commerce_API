using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Domain.Entities.Orders
{
    public class OrderAddress
    {
        public OrderAddress()
        {
        }

        public OrderAddress(
            string firstName,
            string lastName,
            string street,
            string city,
            string country)
        {
            FirstName = firstName;
            LastName = lastName;
            Street = street;
            City = city;
            Country = country;
        }

        public string FirstName { get; private set; } = string.Empty;

        public string LastName { get; private set; } = string.Empty;

        public string Street { get; private set; } = string.Empty;

        public string City { get; private set; } = string.Empty;

        public string Country { get; private set; } = string.Empty;
    }
}

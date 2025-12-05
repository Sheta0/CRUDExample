using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs
{
    /// <summary>
    /// DTO Class represents a request to add a new country.
    /// </summary>
    public class CountryAddRequest
    {
        public string? CountryName { get; set; }

        public Country ToCountry()
        {
            return new Country()
            {
                CountryName = CountryName
            };
        }
    }
}

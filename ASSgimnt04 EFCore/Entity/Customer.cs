using ASSgimnt04_EFCore.Entity.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ASSgimnt04_EFCore.Entity
{
    internal class Customer
    {
        public int Id { get; set; }
        public string Address { get; set; } = null!;
        public string Email { get; set; }=null!;
        public string FullName { get; set; } = null!;
        public string? DateOfBirth { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public CustomerType CustomerType { get; set; } = default!;
        public int NationalID   { get; set; }
        public ICollection<CustomerAccount>? CustomerAccounts { get; set; }



    }
}

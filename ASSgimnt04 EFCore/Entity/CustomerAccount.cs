using ASSgimnt04_EFCore.Entity.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ASSgimnt04_EFCore.Entity
{
    internal class CustomerAccount
    {
        public DateTime OwnerShipStartDate { get; set; }
        public OwnershipType OwnerShipType { get; set; } = default!;
        public string AccountStatus { get; set; }=null!;

        public Customer Customers { get; set; } = default!;
        public int CustomersID { get; set; }
        
        public Account Accounts { get; set; } = default!;
        public int AccountsID { get; set; }

    }
}

using ASSgimnt04_EFCore.Entity.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ASSgimnt04_EFCore.Entity
{
    internal class Account
    {
        [Key]
        public int AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; } = default!;
       public string OpenDate { get; set; }= default!;
        public AccountType AccountType { get; set; } = default!;
        public Branch Branch { get; set; } = default!;
        public int BranchId { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }

        public ICollection<CustomerAccount>? CustomerAccounts { get; set; }

    }
}

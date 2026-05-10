using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ASSgimnt04_EFCore.Entity
{
    internal class Transaction
    {
        [Key]
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount   { get; set; }
        public string TransactionType { get; set; } = null!;
        public string? Note { get; set; }
        public Account Account { get; set; } = default!;
        public int AccountID { get; set; }
    }
}

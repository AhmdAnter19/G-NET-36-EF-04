using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ASSgimnt04_EFCore.Entity
{
    internal class Branch
    {
        [Key]
        public int Code { get; set; }
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public Manager Manager { get; set; } = default!;
        public int ManagerId { get; set; }
        public ICollection<Account>? Accounts { get; set; }

    }
}

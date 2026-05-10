using System;
using System.Collections.Generic;
using System.Text;

namespace ASSgimnt04_EFCore.Entity
{
    internal class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public string? HireDate { get; set; }
        public Branch Branch { get; set; } = default!;


    }
}

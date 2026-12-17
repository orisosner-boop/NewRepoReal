using System;
using System.Collections.Generic;
using System.Text;

namespace WiseCart.Models
{
    public class AuthResult
    {
        public bool IsSuccess { get; set; }

        public string ErrorMessage { get; set; } = "";

        public User? AuthenticatedUser { get; set; }
    }
}

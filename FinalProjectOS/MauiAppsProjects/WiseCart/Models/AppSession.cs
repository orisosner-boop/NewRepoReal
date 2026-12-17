using System;
using System.Collections.Generic;
using System.Text;

namespace WiseCart.Models
{
    public static class AppSession
    {
        public static User? CurrentUser { get; set; }
        public static bool IsAdmin =>
            CurrentUser != null && CurrentUser.Role == "Admin";
    
    }
}

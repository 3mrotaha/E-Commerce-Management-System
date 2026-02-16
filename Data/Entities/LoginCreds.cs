using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Entities
{
    [Owned]
    public class LoginCreds
    {
        public string Username { get; set; } = null!;

        public string Password { get; set; } = null!;


        public override string ToString()
        {
            return $"Username: {Username}, Password: {new string('*', Password.Length)}";
        }
    }
}

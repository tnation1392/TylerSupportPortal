using System;
using System.Collections.Generic;
using System.Text;

namespace TylerSupportPortal.Tests.Models
{
    //Creates an ApiUser object with an Id, Name, Username, and Email.
    internal class ApiUser
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}



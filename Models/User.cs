using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQLiteApp.Models
{
    public class User
    {
        // --- Constants for Max Lengths ---
        public const int MaxEmailLength = 50;
        public const int MaxNameLength = 30;

        /// <summary>
        /// The unique identifier for the user.
        /// </summary>
        [PrimaryKey]
        public string UserId { get; set; }

        /// <summary>
        /// The user's email address.
        /// </summary>
        [MaxLength(MaxEmailLength)]
        public string Email { get; set; }

        /// <summary>
        /// The hashed password of the user.
        /// </summary>
        public string PasswordHash { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Comparator.Shared.DTOs.Users
{
    public class DeleteAccountRequestDto
    {
        [Required(ErrorMessage = "Password is required to confirm account deletion.")]
        public string Password { get; set; } = string.Empty;
    }
}

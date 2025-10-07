using System.ComponentModel.DataAnnotations;

namespace Quiz_platfrom.Models {
    public class User {
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        // hashed password
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
<<<<<<< HEAD
        public string? DisplayName { get; set; }

=======

        public string? DisplayName { get; set; }
>>>>>>> eff9250eab28166ecda265f44d180fd65c8b157f
    }
}


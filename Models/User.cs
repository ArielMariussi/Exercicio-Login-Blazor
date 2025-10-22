using System.ComponentModel.DataAnnotations;

namespace TesteBlazorServer.Models;

public class User
{
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "O email é obrigatorio")]
    [EmailAddress(ErrorMessage = "Email invalido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha e obrigatoria")]
    [MinLength(6,ErrorMessage = "A senha deve ter pelo menos 6 caracteres")]
    public string Password { get; set; } = string.Empty;
}

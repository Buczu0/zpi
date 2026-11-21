using System.ComponentModel.DataAnnotations;

namespace WebStore.ViewModels.VM;

public sealed class LoginUserVm
{
    private string login = "";
    [Required(ErrorMessage = "E-mail jest wymagany.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "E-mail musi mieć od 6 do 50 znaków.")]
    [EmailAddress(ErrorMessage = "Podaj poprawny e-mail.")]
    public string Login { get => login; set => login = value?.Trim() ?? ""; }

    [Required(ErrorMessage = "Hasło jest wymagane.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Hasło musi mieć od 6 do 100 znaków.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

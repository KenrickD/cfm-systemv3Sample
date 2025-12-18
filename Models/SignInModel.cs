using System.ComponentModel.DataAnnotations;

public class SignInModel
{
    [Required(ErrorMessage = "Username is required")]
    [Display(Name = "Username")]
    public string Username { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; }

    public bool RememberMe { get; set; } // Optional
}

public class SignInResponse
{
    public int idWebUser { get; set; }
    public string name { get; set; }
    public string accessToken { get; set; }
    public string authenticationType { get; set; }
    public string appCode { get; set; }
    public DateTime tokenExpirationDate { get; set; }
    public bool isPIC { get; set; }
    public bool isTechnician { get; set; }
    public bool isUser { get; set; }
}

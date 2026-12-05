using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentWebApp.Models;

namespace StudentWebApp.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Атыңды енгіз.")]
        [StringLength(50)]
        [Display(Name = "Аты")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Тегіңді енгіз.")]
        [StringLength(50)]
        [Display(Name = "Тегі")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Электрондық поштаңды енгіз.")]
        [EmailAddress(ErrorMessage = "Электрондық пошта пішімі дұрыс емес.")]
        [Display(Name = "Электрондық пошта")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Құпиясөзді енгіз.")]
        [StringLength(
            100,
            ErrorMessage = "Құпиясөз кемінде 8 таңбадан тұруы керек.",
            MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Құпиясөз")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Құпиясөзді қайталап енгіз.")]
        [DataType(DataType.Password)]
        [Compare(
            nameof(Password),
            ErrorMessage = "Құпиясөздер бірдей емес.")]
        [Display(Name = "Құпиясөзді қайтала")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl ?? Url.Content("~/");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new ApplicationUser
        {
            UserName = Input.Email,
            Email = Input.Email,
            FirstName = Input.FirstName,
            LastName = Input.LastName
        };

        var createResult = await _userManager.CreateAsync(user, Input.Password);

        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Student");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        await _signInManager.SignInAsync(user, isPersistent: false);

        return LocalRedirect(ReturnUrl);
    }
}
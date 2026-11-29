using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
namespace COMP2139_ICE.Areas.Identity.Pages.Account;
[AllowAnonymous]
public class ConfirmEmailModel(UserManager<IdentityUser> users) : PageModel
{
public string StatusMessage { get; set; } = "";
public async Task<IActionResult> OnGetAsync(string? userId, string? code)
{
if (userId == null || code == null) return BadRequest();
var user = await users.FindByIdAsync(userId);
if (user == null) return NotFound();
try { code = System.Text.Encoding.UTF8.GetString(Microsoft.AspNetCore.WebUtilities.WebEncoders.Base64UrlDecode(code)); }
catch (FormatException) { return BadRequest(); }
var result = await users.ConfirmEmailAsync(user, code);
StatusMessage = result.Succeeded ? "Thank you for confirming your email." : "Email confirmation failed.";
return Page();
}
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Compte
{
    [AllowAnonymous]
    public class AccesRefuseModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}

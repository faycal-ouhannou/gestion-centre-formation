
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Candidat
{
    [Authorize(Roles = "Candidat")]
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}

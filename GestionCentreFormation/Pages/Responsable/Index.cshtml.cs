
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionCentreFormation.Pages.Responsable
{
    [Authorize(Roles = "Responsable")]
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}

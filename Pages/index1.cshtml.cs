using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor_Manipulation_tp.Pages
{
    public class index1Model : PageModel
    {
        public string information { get; set; }
        public void OnGet()
        {
        }
        public void OnPost(Client c)
        {
            this.information = string.Format("Les informations saisies sont : {0} , {1} , {2} ,{3}", c.nom, c.prenom, c.telephone, c.adresse);
        }
    }
}

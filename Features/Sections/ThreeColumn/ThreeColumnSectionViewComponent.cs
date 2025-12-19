using Microsoft.AspNetCore.Mvc;
using Kentico.PageBuilder.Web.Mvc;
using Kickstart.Web.Features.Sections.ThreeColumn;

// REGISTRASI SECTION
[assembly: RegisterSection(
    identifier: "Kickstart.Sections.ThreeColumn",
    name: "3 Kolom",
    propertiesType: typeof(ThreeColumnSectionProperties),
    customViewName: "~/Features/Sections/ThreeColumn/_ThreeColumnSection.cshtml")]

namespace Kickstart.Web.Features.Sections.ThreeColumn
{
    public class ThreeColumnSectionViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(ComponentViewModel<ThreeColumnSectionProperties> sectionProperties)
        {
            return View("~/Features/Sections/ThreeColumn/_ThreeColumnSection.cshtml", sectionProperties);
        }
    }
}
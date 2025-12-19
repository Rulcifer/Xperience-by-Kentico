using Microsoft.AspNetCore.Mvc;
using Kentico.PageBuilder.Web.Mvc;
using Kickstart.Web.Features.Widgets.Hero;

// REGISTRASI WIDGET DI SINI
[assembly: RegisterWidget(
    identifier: "Kickstart.Widgets.Hero",
    name: "Hero Section",
    propertiesType: typeof(HeroWidgetProperties),
    customViewName: "~/Features/Widgets/Hero/_HeroWidget.cshtml")]

namespace Kickstart.Web.Features.Widgets.Hero
{
    public class HeroWidgetViewComponent : ViewComponent
    {
        // Logic untuk menampilkan widget
        public IViewComponentResult Invoke(ComponentViewModel<HeroWidgetProperties> widgetProperties)
        {
            // Kita langsung lempar properties ke View
            return View("~/Features/Widgets/Hero/_HeroWidget.cshtml", widgetProperties);
        }
    }
}
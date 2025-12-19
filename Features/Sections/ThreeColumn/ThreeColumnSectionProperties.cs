using Kentico.Forms.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;
using Kentico.Xperience.Admin.Base.Forms; // Namespace untuk EditingComponent

namespace Kickstart.Web.Features.Sections.ThreeColumn
{
    public class ThreeColumnSectionProperties : ISectionProperties
    {
        // Kita beri opsi untuk menambahkan Judul di atas Section
        [EditingComponent("Kentico.TextInput", Label = "Judul Section (Opsional)", Order = 1)]
        public string Title { get; set; }
        
        // Opsional: Warna Background (bisa dikembangkan nanti)
    }
}
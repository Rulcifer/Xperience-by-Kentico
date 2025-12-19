using Kentico.Forms.Web.Mvc;
using Kentico.PageBuilder.Web.Mvc;
// [WAJIB] Namespace ini tempat [EditingComponent] berada
using Kentico.Xperience.Admin.Base.Forms; 

namespace Kickstart.Web.Features.Widgets.Hero
{
    public class HeroWidgetProperties : IWidgetProperties
    {
        // 1. Input Judul
        // Kita pakai string "Kentico.TextInput" agar tidak perlu using namespace ribet
        [EditingComponent("Kentico.TextInput", Label = "Judul Utama", Order = 1)]
        public string Title { get; set; } = "Judul Hero";

        // 2. Input Sub-Judul (TextArea untuk teks panjang)
        [EditingComponent("Kentico.TextArea", Label = "Deskripsi Singkat", Order = 2)]
        public string Description { get; set; } = "Deskripsi singkat di sini...";

        // 3. Input Teks Tombol
        [EditingComponent("Kentico.TextInput", Label = "Teks Tombol (CTA)", Order = 3)]
        public string CallToActionText { get; set; } = "Klik Saya";

        // 4. Input Link Tombol
        [EditingComponent("Kentico.TextInput", Label = "Link Tujuan (URL)", Order = 4)]
        public string CallToActionUrl { get; set; } = "/";

        // 5. Input Gambar
        [EditingComponent("Kentico.TextInput", Label = "URL Gambar", Order = 5)]
        public string ImageUrl { get; set; } = "https://placehold.co/600x400";
    }
}
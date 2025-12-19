using Kentico.Forms.Web.Mvc;
using Kickstart.Web.Features.FormComponents.Rating;
using Microsoft.AspNetCore.Mvc;

// [PERBAIKAN]: Tambahkan properti 'ViewName' agar sistem tahu lokasi file .cshtml-nya
[assembly: RegisterFormComponent(
    "Kickstart.FormComponents.Rating",
    typeof(RatingComponent),
    "Rating Bintang (1-5)",
    Description = "Input untuk memberikan nilai 1 sampai 5",
    IconClass = "icon-star",
    ViewName = "~/Features/FormComponents/Rating/_Rating.cshtml")] // <--- PENTING: Lokasi File View

namespace Kickstart.Web.Features.FormComponents.Rating
{
    public class RatingComponent : FormComponent<RatingProperties, int>
    {
        [BindableProperty]
        public int Value { get; set; } = 5;

        public override int GetValue()
        {
            return Value;
        }

        public override void SetValue(int value)
        {
            Value = value;
        }
    }
}
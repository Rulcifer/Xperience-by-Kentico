using Kentico.Forms.Web.Mvc;
using CMS.DataEngine;

namespace Kickstart.Web.Features.FormComponents.Rating
{
    public class RatingProperties : FormComponentProperties<int>
    {
        // 1. Constructor: Wajib set Tipe Data Database
        public RatingProperties()
            : base(FieldDataType.Integer)
        {
            Label = "Beri kami nilai";
        }

        // 2. PERBAIKAN UTAMA: Override Property DefaultValue (Bukan Method)
        public override int DefaultValue { get; set; } = 5;
    }
}
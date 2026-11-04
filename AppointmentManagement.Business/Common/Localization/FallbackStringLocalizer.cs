using Microsoft.Extensions.Localization;

namespace AppointmentManagement.API.Common.Localization
{
    public class FallbackStringLocalizer : IStringLocalizer
    {
        private readonly IStringLocalizer _primaryLocalizer;
        private readonly IStringLocalizer _fallbackLocalizer;

        public FallbackStringLocalizer(IStringLocalizer primaryLocalizer, IStringLocalizer fallbackLocalizer)
        {
            _primaryLocalizer = primaryLocalizer;
            _fallbackLocalizer = fallbackLocalizer;
        }

        public LocalizedString this[string name]
        {
            get
            {
                // ابحث أولاً في ملف الخدمة الأساسي (مثل AuthMessages)
                var result = _primaryLocalizer[name];

                // إذا لم يتم العثور على المفتاح، ابحث تلقائياً في ملف الـ SharedResources
                if (result.ResourceNotFound)
                {
                    return _fallbackLocalizer[name];
                }

                return result;
            }
        }

        public LocalizedString this[string name, params object[] arguments]
        {
            get
            {
                var result = _primaryLocalizer[name, arguments];
                if (result.ResourceNotFound)
                {
                    return _fallbackLocalizer[name, arguments];
                }
                return result;
            }
        }

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentContexts)
        {
            return _primaryLocalizer.GetAllStrings(includeParentContexts)
                .Concat(_fallbackLocalizer.GetAllStrings(includeParentContexts));
        }
    }
}
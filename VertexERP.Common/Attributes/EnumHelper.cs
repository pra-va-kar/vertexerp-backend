using System.Reflection;

namespace VertexERP.Common.Attributes
{
    public class EnumHelper
    {
        public static string GetDisplayString(Enum value)
        {
            var type = value.GetType();
            var memberInfo = type.GetMember(value.ToString()).FirstOrDefault();

            if (memberInfo != null)
            {
                var displayStringAttribute = memberInfo.GetCustomAttribute<DisplayStringAttribute>();
                return displayStringAttribute?.DisplayString ?? value.ToString();
            }

            return value.ToString();
        }
    }
}

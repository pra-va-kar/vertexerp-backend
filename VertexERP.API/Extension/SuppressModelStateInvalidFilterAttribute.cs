using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace VertexAccounting.Api.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class SuppressModelStateInvalidFilterAttribute : Attribute, IActionModelConvention
    {
        public void Apply(ActionModel action)
        {
            for (var i = 0; i < action.Filters.Count; i++)
            {
                var value = action.Filters[i].ToString();
                if (value.Contains("ModelStateInvalidFilter"))
                {
                    action.Filters.RemoveAt(i);
                    break;
                }
            }
        }
    }
}

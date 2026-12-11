using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace App.Shared.Web;

/**
 * Los enums de la URL llegan igual que en el JSON (IN_REVIEW). Sin esto, ASP.NET Core solo reconoce el nombre de C#
 * (InReview) y un filtro por un estado de dos palabras responde 400.
 */
public sealed class EnumModelBinder : IModelBinder, IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context) => context.Metadata.IsEnum ? this : null;

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var text = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;
        if (string.IsNullOrWhiteSpace(text)) return Task.CompletedTask;

        var type = bindingContext.ModelMetadata.UnderlyingOrModelType;
        if (Enum.TryParse(type, text.Replace("_", string.Empty), true, out var value) && Enum.IsDefined(type, value!))
        {
            bindingContext.Result = ModelBindingResult.Success(value);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "El valor no es válido.");
        }

        return Task.CompletedTask;
    }
}

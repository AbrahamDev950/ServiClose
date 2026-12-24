using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ServiClose.Helpers;

public class TypeBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var nombrePropiedad = bindingContext.ModelName;
        var proveedorValores = bindingContext.ValueProvider.GetValue(nombrePropiedad);
        
        if (proveedorValores == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        try
        {
            if (proveedorValores.FirstValue != null)
            {
                var valorDeselearizado = JsonSerializer.Deserialize(proveedorValores.FirstValue, bindingContext.ModelType);
                bindingContext.Result = ModelBindingResult.Success(valorDeselearizado);
            }
        }
        catch (Exception)
        {
            bindingContext.ModelState.AddModelError(nombrePropiedad, $"No se pudo deserializar el valor proporcionado para la propiedad '{nombrePropiedad}'.");
        }

        return Task.CompletedTask;
    }
}
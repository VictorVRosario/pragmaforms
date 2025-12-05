using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class ContactoModel : PageModel
{
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(
        string Nombre,
        string Apellido,
        string Email,
        string Telefono,
        string Documento,
        string Proyecto,
        string Lote,
        string Manzana,
        string TipoSolicitud,
        string? RazonDesistimiento,
        IFormFile? CopiaDocumento,
        List<IFormFile>? Archivos)
    {
        // Aquí puedes procesar los datos
        // Por ejemplo: guardar en base de datos, enviar email, llamar a Power Automate, etc.

        // Por ahora solo mostramos confirmación
        ViewData["Confirmacion"] = $"¡Gracias {Nombre} {Apellido}! Tu solicitud de {GetTipoSolicitudNombre(TipoSolicitud)} ha sido recibida. Te contactaremos al correo {Email}.";
        
        return Page();
    }

    private string GetTipoSolicitudNombre(string tipo)
    {
        return tipo switch
        {
            "construccion" => "aprobación de construcción",
            "traspaso" => "traspaso y/o cesión de inmueble",
            "subdivision" => "subdivisión de inmueble",
            "reventa" => "reventa",
            "mensura" => "actualización de mensura",
            "financiamiento" => "financiamiento",
            "desistimiento" => "desistimiento",
            _ => tipo
        };
    }
}
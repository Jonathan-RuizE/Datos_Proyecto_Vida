using Microsoft.AspNetCore.Mvc;
using System;
[ApiController]
[Route("api/[controller]")]
public class RegistroController : ControllerBase
{
    [HttpPost]
    public IActionResult Registrar([FromForm] string nombre, [FromForm] string apellidos, [FromForm] string tipoDocumento, [FromForm] string numeroDocumento, [FromForm] string correo, [FromForm] DateTime fechaNacimiento, [FromForm] string contraseña)
    {
        Datos datos = new Datos();
        datos.GuardarRegistro(nombre, apellidos, tipoDocumento, numeroDocumento, correo, fechaNacimiento, contraseña);
        return Ok("Registro guardado correctamente");
    }
}

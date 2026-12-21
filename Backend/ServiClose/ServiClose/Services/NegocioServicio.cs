using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using ServiClose.Data;
using ServiClose.DTOs;
using ServiClose.Entidades;
using ServiClose.Excepciones;
using ServiClose.Mappers;

namespace ServiClose.Services;

/// <summary>
/// Implementación del servicio de negocios, proporciona
/// métodos para manejar operaciones relacionadas con la entidad Negocio.
/// </summary>
public class NegocioServicio : INegocioServicio
{
    private readonly ApplicationDbContext _context;
    private readonly NegocioMapper _negocioMapper;

    public NegocioServicio(ApplicationDbContext context, NegocioMapper negocioMapper)
    {
        _context = context;
        _negocioMapper = negocioMapper;
    }

    /// <summary>
    /// Obtiene todos los negocios de la base de datos y los convierte a DTOs para su retorno.
    /// </summary>
    /// <returns></returns>
    public async Task<IEnumerable<NegocioDto>> ObtenerNegocios()
    {
        var negocios = await _context.Negocios.AsNoTracking().ToListAsync();
        return negocios.Select(_negocioMapper.ToDto);
    }

    /// <summary>
    /// Obtiene un negocio específico por su Id y lo convierte a DTO para su retorno.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<NegocioDto> ObtenerNegocioPorId(int id)
    {
        var negocio = ObtenerOLanzar(id); 
        return await negocio.ContinueWith(task => _negocioMapper.ToDto(task.Result));
    }

    /// <summary>
    /// Crea un nuevo negocio en la base de datos a partir de los datos proporcionados en el DTO de creación.
    /// </summary>
    /// <param name="requestCreacionDto"></param>
    /// <returns></returns>
    public async Task<NegocioDto> CrearNegocio(CreacionNegocioDto requestCreacionDto)
    {
        await ValidarNombreUnico(requestCreacionDto.Nombre.Trim());
        await ValidarEmailUnico(requestCreacionDto.Email.Trim());
        await ValidarTelefonoUnico(requestCreacionDto.Telefono.Trim());

        var nuevoNegocio = _negocioMapper.ToEntity(requestCreacionDto);
        RecortarCampos(nuevoNegocio);
        nuevoNegocio.FechaCreacion = DateTime.UtcNow;

        _context.Negocios.Add(nuevoNegocio);
        await _context.SaveChangesAsync();
        return _negocioMapper.ToDto(nuevoNegocio);
    }

    /// <summary>
    /// Actualiza un negocio existente en la base de datos a partir de los datos proporcionados en el DTO de actualización.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestActualizarDto"></param>
    /// <returns></returns>
    public async Task<NegocioDto> ActualizarNegocio(int id, ActualizarNegocioDto requestActualizarDto)
    {
        var negocio = await ObtenerOLanzar(id);

        await ValidarNombreUnico(requestActualizarDto.Nombre.Trim(), id);
        await ValidarEmailUnico(requestActualizarDto.Email.Trim(), id);
        await ValidarTelefonoUnico(requestActualizarDto.Telefono.Trim(), id);

        _negocioMapper.UpdateEntity(requestActualizarDto, negocio);
        RecortarCampos(negocio);
        negocio.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return _negocioMapper.ToDto(negocio);
    }

    /// <summary>
    /// Actualiza parcialmente un negocio existente en la base de datos a partir de los datos proporcionados en el DTO de parcheo.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="requestPatchDto"></param>
    /// <returns></returns>
    public async Task<NegocioDto> ParchearNegocio(int id, PatchNegocioDto requestPatchDto)
    {
        var negocio = await ObtenerOLanzar(id);

        if (requestPatchDto.Nombre is not null)
            await ValidarNombreUnico(requestPatchDto.Nombre.Trim(), id);

        if (requestPatchDto.Email is not null)
            await ValidarEmailUnico(requestPatchDto.Email.Trim(), id);

        if (requestPatchDto.Telefono is not null)
            await ValidarTelefonoUnico(requestPatchDto.Telefono.Trim(), id);

        _negocioMapper.UpdateEntity(requestPatchDto, negocio);
        RecortarCampos(negocio);
        negocio.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return _negocioMapper.ToDto(negocio);
    }


    /// <summary>
    /// Elimina un negocio existente de la base de datos por su Id.
    /// </summary>
    /// <param name="id"></param>
    public async Task EliminarNegocio(int id)
    {
        var validarNegocioExistente = await ObtenerOLanzar(id);
        _context.Negocios.Remove(validarNegocioExistente);
        await _context.SaveChangesAsync();
    }
    
    /// <summary>
    /// Obtiene un negocio por su Id o lanza una excepción si no se encuentra.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="NotFoundException"></exception>
    private async Task<Negocio> ObtenerOLanzar(int id) =>
        await _context.Negocios.FindAsync(id)
        ?? throw new NotFoundException($"No se encontró el negocio con Id {id}.");

    /// <summary>
    /// Valida que el nombre del negocio sea único en la base de datos.
    /// </summary>
    /// <param name="nombre"></param>
    /// <param name="idExcluir"></param>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ConflictException"></exception>
    private async Task ValidarNombreUnico(string nombre, int? idExcluir = null)
    {
        if (!Regex.IsMatch(nombre, @"^[\p{L}\p{N}\s.'&-]+$"))
            throw new ArgumentException("El nombre del negocio contiene caracteres no permitidos.");

        if (await _context.Negocios.AnyAsync(n => n.Nombre == nombre && (idExcluir == null || n.Id != idExcluir)))
            throw new ConflictException($"Ya existe un negocio con el nombre '{nombre}'.");
    }

    /// <summary>
    /// Valida que el correo electrónico del negocio sea único en la base de datos y tenga un formato válido.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="idExcluir"></param>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ConflictException"></exception>
    private async Task ValidarEmailUnico(string email, int? idExcluir = null)
    {
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") && email.Contains(" "))
            throw new ArgumentException("El correo electrónico no es válido.");

        if (await _context.Negocios.AnyAsync(n => n.Email == email && (idExcluir == null || n.Id != idExcluir)))
            throw new ConflictException($"Ya existe un negocio con el correo electrónico '{email}'.");
    }

    /// <summary>
    /// Valida que el número de teléfono del negocio sea único en la base de datos y tenga un formato válido.
    /// </summary>
    /// <param name="telefono"></param>
    /// <param name="idExcluir"></param>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="ConflictException"></exception>
    private async Task ValidarTelefonoUnico(string telefono, int? idExcluir = null)
    {
        if (!Regex.IsMatch(telefono, @"^\+?\d{1,3}?[- .]?\(?\d{1,4}?\)?[- .]?\d{1,4}[- .]?\d{1,9}$") 
            && telefono.Contains(" ") && telefono.Length < 7 || telefono.Length > 10)
            throw new ArgumentException("El número de teléfono no es válido.");

        if (await _context.Negocios.AnyAsync(n => n.Telefono == telefono && (idExcluir == null || n.Id != idExcluir)))
            throw new ConflictException($"Ya existe un negocio con el número de teléfono '{telefono}'.");
    }
    
    /// <summary>
    /// Recorta los campos de texto del negocio para eliminar espacios al inicio y al final.
    /// </summary>
    /// <param name="negocio"></param>
    private static void RecortarCampos(Negocio negocio)
    {
        negocio.Nombre = negocio.Nombre.Trim();
        negocio.Email = negocio.Email.Trim();
        negocio.Telefono = negocio.Telefono.Trim();
    }
}
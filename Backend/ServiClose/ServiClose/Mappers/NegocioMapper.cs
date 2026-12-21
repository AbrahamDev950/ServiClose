using Riok.Mapperly.Abstractions;
using ServiClose.DTOs;
using ServiClose.Entidades;

namespace ServiClose.Mappers;

/// <summary>
/// Mapper para la entidad Negocio, proporciona métodos para convertir entre la entidad Negocio y sus DTOs correspondientes.
/// </summary>
[Mapper(AllowNullPropertyAssignment = false)]
public partial class NegocioMapper
{
    // Entidad -> DTO de lectura
    [MapperIgnoreSource(nameof(Negocio.NegocioCategorias))]
    public partial NegocioDto ToDto(Negocio source);
    // Lista de entidades -> Lista de DTOs
    public partial List<NegocioDto> ToDto(List<Negocio> source);

    // DTO de creación -> Entidad
    [MapperIgnoreSource(nameof(CreacionNegocioDto.CoverImagenUrl))]
    [MapperIgnoreTarget(nameof(Negocio.Id))]
    [MapperIgnoreTarget(nameof(Negocio.NegocioCategorias))]
    [MapperIgnoreTarget(nameof(Negocio.Activo))]
    [MapperIgnoreTarget(nameof(Negocio.FechaCreacion))]
    [MapperIgnoreTarget(nameof(Negocio.FechaActualizacion))]
    public partial Negocio ToEntity(CreacionNegocioDto source);
    

    // Actualizar una entidad ya existente (rastreada por EF)
    [MapperIgnoreTarget(nameof(Negocio.Id))]
    [MapperIgnoreTarget(nameof(Negocio.NegocioCategorias))]
    [MapperIgnoreTarget(nameof(Negocio.FechaCreacion))]
    [MapperIgnoreTarget(nameof(Negocio.FechaActualizacion))]
    public partial void UpdateEntity(ActualizarNegocioDto source, Negocio target);

    // Parchear una entidad ya existente (rastreada por EF)
    [MapperIgnoreTarget(nameof(Negocio.Id))]
    [MapperIgnoreTarget(nameof(Negocio.NegocioCategorias))]
    [MapperIgnoreTarget(nameof(Negocio.FechaCreacion))]
    [MapperIgnoreTarget(nameof(Negocio.FechaActualizacion))]
    public partial void UpdateEntity(PatchNegocioDto source, Negocio target);
}
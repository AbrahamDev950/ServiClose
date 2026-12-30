using Riok.Mapperly.Abstractions;
using ServiClose.DTOs.Categoria;
using ServiClose.Entidades;

namespace ServiClose.Mappers;

[Mapper]
public partial class CategoriaMapper
{
    // Entidad -> DTO de lectura
    [MapperIgnoreSource(nameof(Categoria.NegocioCategorias))]
    public partial CategoriaDto ToDto(Categoria source);

    public partial List<CategoriaDto> ToDto(List<Categoria> source);

    // DTO de creación -> Entidad
    [MapperIgnoreTarget(nameof(Categoria.Id))]
    [MapperIgnoreTarget(nameof(Categoria.NegocioCategorias))]
    [MapperIgnoreTarget(nameof(Categoria.Activo))]
    public partial Categoria ToEntity(CreacionCategoriaDto source);
    

    // Actualizar una entidad ya existente (rastreada por EF)
    [MapperIgnoreTarget(nameof(Categoria.Id))]
    [MapperIgnoreTarget(nameof(Categoria.NegocioCategorias))]
    public partial void UpdateEntity(ActualizarCategoriaDto source, Categoria target);
}
namespace Fantasy.Api.Features.Countries;

public class CountriesEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapApiGroup("countries");
        group.MapCrud<Country>(list: false, getById: false);
        group.MapGet("", GetAll.Handle);
        group.MapGet("{id:int}", GetById.Handle);
        group.MapGet("combo", GetCombo.Handle).AllowAnonymous();
        group.MapGet("paginated", GetPaginated.Handle);
        group.MapGet("totalRecordsPaginated", GetPaginated.TotalRecords);
    }
}

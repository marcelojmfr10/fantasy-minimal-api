namespace Fantasy.Api.Common.Endpoints;

/// <summary>
/// PaginationDTO desde la query con todos los campos opcionales.
/// </summary>
public class Paging : PaginationDTO
{
    public static ValueTask<Paging?> BindAsync(HttpContext context)
    {
        var query = context.Request.Query;
        var paging = new Paging
        {
            Filter = query["filter"],
            Email = query["email"]
        };

        if (int.TryParse(query["id"], out var id)) paging.Id = id;
        if (int.TryParse(query["id2"], out var id2)) paging.Id2 = id2;
        if (int.TryParse(query["page"], out var page)) paging.Page = page;
        if (int.TryParse(query["recordsNumber"], out var records)) paging.RecordsNumber = records;

        return ValueTask.FromResult<Paging?>(paging);
    }
}

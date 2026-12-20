namespace Fantasy.Api.Features.Predictions;

public class PredictionsEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapApiGroup("predictions");
        group.MapCrud<Prediction>(getById: false);
        group.MapGet("{id:int}", GetById.Handle);
        group.MapGet("paginated", GetPaginated.Handle);
        group.MapGet("totalRecordsPaginated", GetPaginated.TotalRecords);
        group.MapGet("positions", GetPositions.Handle).AllowAnonymous();
        group.MapGet("totalRecordsForPositionsPaginated", GetPositions.TotalRecords).AllowAnonymous();
        group.MapGet("paginatedAllPredictions", GetAllPredictions.Handle);
        group.MapGet("totalRecordsPaginatedAllPredictions", GetAllPredictions.TotalRecords);
        group.MapGet("paginatedBalance", GetBalance.Handle);
        group.MapGet("totalRecordsBalance", GetBalance.TotalRecords);
        group.MapPost("full", Create.Handle);
        group.MapPut("full", Update.Handle).OwnerWrite();
    }
}

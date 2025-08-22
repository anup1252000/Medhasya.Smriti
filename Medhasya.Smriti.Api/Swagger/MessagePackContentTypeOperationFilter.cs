using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Medhasya.Smriti.Api.Swagger;

/// <summary>
/// Adds both MessagePack and JSON as supported content types for all operations in Swagger.
/// </summary>
public class MessagePackContentTypeOperationFilter : IOperationFilter
{
    private const string MsgPack = "application/x-msgpack";
    private const string Json = "application/json";

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // Add both MessagePack and JSON to request body content types
        if (operation.RequestBody != null)
        {
            var first = operation.RequestBody.Content.FirstOrDefault().Value;
            if (first != null)
            {
                if (!operation.RequestBody.Content.ContainsKey(Json))
                    operation.RequestBody.Content.Add(Json, first);
                if (!operation.RequestBody.Content.ContainsKey(MsgPack))
                    operation.RequestBody.Content.Add(MsgPack, first);
            }
        }
        // Add both MessagePack and JSON to response content types
        foreach (var response in operation.Responses)
        {
            var first = response.Value.Content.FirstOrDefault().Value;
            if (first != null)
            {
                if (!response.Value.Content.ContainsKey(Json))
                    response.Value.Content.Add(Json, first);
                if (!response.Value.Content.ContainsKey(MsgPack))
                    response.Value.Content.Add(MsgPack, first);
            }
        }
    }
}

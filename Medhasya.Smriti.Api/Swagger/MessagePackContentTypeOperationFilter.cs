using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Medhasya.Smriti.Api.Swagger;

/// <summary>
/// Adds both MessagePack and JSON as supported content types for all operations in Swagger.
/// This filter ensures that each API operation supports both MessagePack and JSON formats for request and response bodies.
/// </summary>
public class MessagePackContentTypeOperationFilter : IOperationFilter
{
    /// <summary>
    /// The MIME type for MessagePack content format.
    /// </summary>
    private const string MsgPack = "application/x-msgpack";

    /// <summary>
    /// The MIME type for JSON content format.
    /// </summary>
    private const string Json = "application/json";

    /// <summary>
    /// Applies the filter to add MessagePack and JSON content types to Swagger operations.
    /// </summary>
    /// <param name="operation">The OpenAPI operation to modify.</param>
    /// <param name="context">The operation filter context providing additional information.</param>
    /// <remarks>
    /// This method modifies both request and response content types to ensure they support both MessagePack and JSON formats.
    /// If either format is missing, it will be added while preserving the existing schema.
    /// </remarks>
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

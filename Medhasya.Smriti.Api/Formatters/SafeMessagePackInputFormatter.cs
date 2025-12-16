using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Formatters;
using MessagePack;
using MessagePack.AspNetCoreMvcFormatter;
using MessagePack.Resolvers;

namespace Medhasya.Smriti.Api.Formatters;

/// <summary>
/// MessagePack input formatter that safely handles incoming binary data.
/// Supports LZ4 compression for optimal performance.
/// Uses ContractlessStandardResolver for flexible DTO serialization.
/// </summary>
public class SafeMessagePackInputFormatter : MessagePackInputFormatter
{
    private static readonly MessagePackSerializerOptions Options = 
        MessagePackSerializerOptions.Standard
            .WithCompression(MessagePackCompression.Lz4BlockArray)
            .WithResolver(ContractlessStandardResolver.Instance);

    public SafeMessagePackInputFormatter() : base(Options)
    {
    }

    public override bool CanRead(InputFormatterContext context)
    {
        // Only handle MessagePack content types
        var contentType = context.HttpContext.Request.ContentType;
        
        if (string.IsNullOrEmpty(contentType))
        {
            return false;
        }

        // Accept both application/x-msgpack and application/msgpack
        if (contentType.Contains("application/x-msgpack", StringComparison.OrdinalIgnoreCase) || 
            contentType.Contains("application/msgpack", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }
}

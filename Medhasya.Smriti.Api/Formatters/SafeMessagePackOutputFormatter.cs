using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using MessagePack;
using MessagePack.AspNetCoreMvcFormatter;
using MessagePack.Resolvers;

namespace Medhasya.Smriti.Api.Formatters;

/// <summary>
/// MessagePack output formatter that skips ProblemDetails and lets JSON handle it.
/// Supports LZ4 compression for optimal performance (up to 10x smaller payloads).
/// Uses ContractlessStandardResolver for flexible DTO serialization.
/// </summary>
public class SafeMessagePackOutputFormatter : MessagePackOutputFormatter
{
    private static readonly MessagePackSerializerOptions Options = 
        MessagePackSerializerOptions.Standard
            .WithCompression(MessagePackCompression.Lz4BlockArray)
            .WithResolver(ContractlessStandardResolver.Instance);

    public SafeMessagePackOutputFormatter() : base(Options)
    {
    }

    public override bool CanWriteResult(OutputFormatterCanWriteContext context)
    {
        // Never handle ProblemDetails - let JSON formatter handle error responses
        if (context.ObjectType == typeof(ProblemDetails) ||
            context.ObjectType == typeof(ValidationProblemDetails) ||
            (context.Object != null && context.Object is ProblemDetails))
        {
            return false;
        }
        return base.CanWriteResult(context);
    }
}

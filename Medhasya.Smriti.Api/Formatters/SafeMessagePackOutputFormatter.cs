using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using MessagePack.AspNetCoreMvcFormatter;

namespace Medhasya.Smriti.Api.Formatters;

/// <summary>
/// MessagePack output formatter that skips ProblemDetails and lets JSON handle it.
/// </summary>
public class SafeMessagePackOutputFormatter : MessagePackOutputFormatter
{
    public override bool CanWriteResult(OutputFormatterCanWriteContext context)
    {
        // Never handle ProblemDetails
        if (context.ObjectType == typeof(ProblemDetails) ||
            (context.Object != null && context.Object is ProblemDetails))
        {
            return false;
        }
        return base.CanWriteResult(context);
    }
}

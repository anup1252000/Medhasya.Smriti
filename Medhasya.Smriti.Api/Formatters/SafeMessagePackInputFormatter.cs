using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Formatters;
using MessagePack.AspNetCoreMvcFormatter;

namespace Medhasya.Smriti.Api.Formatters;

/// <summary>
/// MessagePack input formatter that safely handles incoming binary data.
/// </summary>
public class SafeMessagePackInputFormatter : MessagePackInputFormatter
{
    public override bool CanRead(InputFormatterContext context)
    {
// Only handle MessagePack content types
   var contentType = context.HttpContext.Request.ContentType;
      
        if (string.IsNullOrEmpty(contentType))
        {
      return false;
        }

    // Accept both application/x-msgpack and application/msgpack
        if (contentType.Contains("application/x-msgpack") || 
  contentType.Contains("application/msgpack"))
 {
            return true;
        }

        return false;
    }
}

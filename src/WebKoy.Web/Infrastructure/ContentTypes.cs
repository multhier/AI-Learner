using Microsoft.AspNetCore.StaticFiles;
using WebKoy.Model.Rules;

namespace WebKoy.Web.Infrastructure;

public static class ContentTypes
{
    private static readonly FileExtensionContentTypeProvider Provider = Create();

    public static string For(string path)
    {
        if (!Provider.TryGetContentType(path, out var type)) type = "application/octet-stream";
        if (FileTypePolicy.IsEditableText(path) && !type.Contains("charset")) type += "; charset=utf-8";
        return type;
    }

    private static FileExtensionContentTypeProvider Create()
    {
        var p = new FileExtensionContentTypeProvider();
        p.Mappings[".mjs"] = "text/javascript";
        p.Mappings[".webmanifest"] = "application/manifest+json";
        p.Mappings[".md"] = "text/plain";
        p.Mappings[".wasm"] = "application/wasm";
        p.Mappings[".glb"] = "model/gltf-binary";
        p.Mappings[".gltf"] = "model/gltf+json";
        p.Mappings[".avif"] = "image/avif";
        p.Mappings[".opus"] = "audio/ogg";
        return p;
    }
}

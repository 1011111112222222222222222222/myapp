using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.StaticFiles;

namespace VCC.Web;

/// <summary>
/// Đọc ảnh sản phẩm theo tên có dấu hoặc không dấu, đuôi jpg/jpeg/png/webp.
/// VD: yêu cầu "sua-chua-vi-dao.jpg" sẽ tìm được file "sữa chua vị đào.png".
/// </summary>
public static class ProductImages
{
    private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png", ".webp" };

    public static IApplicationBuilder UseProductImages(this WebApplication app)
    {
        var folder = Path.Combine(app.Environment.WebRootPath, "assets", "images", "products");
        var types = new FileExtensionContentTypeProvider();

        return app.Use(async (context, next) =>
        {
            var isRead = HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method);

            if (isRead && context.Request.Path.StartsWithSegments("/assets/images/products", out var rest))
            {
                var file = Find(folder, Path.GetFileName(rest.Value ?? ""));
                if (file is not null)
                {
                    context.Response.ContentType =
                        types.TryGetContentType(file, out var type) ? type : "application/octet-stream";
                    context.Response.Headers.CacheControl = "public,max-age=3600";
                    await context.Response.SendFileAsync(file);
                    return;
                }
            }

            await next();
        });
    }

    private static string? Find(string folder, string name)
    {
        if (!Extensions.Contains(Path.GetExtension(name).ToLowerInvariant()) || !Directory.Exists(folder))
            return null;

        // 1) Đúng tên file
        var exact = Path.Combine(folder, name);
        if (File.Exists(exact)) return exact;

        // 2) So khớp sau khi bỏ dấu; ưu tiên jpg trước
        var wanted = Normalize(Path.GetFileNameWithoutExtension(name));

        return Directory.EnumerateFiles(folder)
            .Where(f => Extensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .Where(f => Normalize(Path.GetFileNameWithoutExtension(f)) == wanted)
            .OrderBy(f => Array.IndexOf(Extensions, Path.GetExtension(f).ToLowerInvariant()))
            .FirstOrDefault();
    }

    private static string Normalize(string text)
    {
        var result = new StringBuilder();

        foreach (var c in text.ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;

            if (char.IsAsciiLetterOrDigit(c)) result.Append(c);
            else if (result.Length > 0 && result[^1] != '-') result.Append('-');
        }

        // "việt quốc" là tên file gõ nhầm của "việt quất"
        return result.ToString().Trim('-').Replace("viet-quoc", "viet-quat");
    }
}
/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using PdfSharp.Fonts;

namespace Althaf.Web.SharedKernel.Helpers;

public class FileFontResolver : IFontResolver
{
    private const string Regular = "TimelessSans-SansRegular";
    private const string Bold = "TimelessSans-SansBold";
    private const string Italic = "TimelessSans-SansRegularItalic";
    private const string BoldItalic = "TimelessSans-SansBoldItalic";

    public FontResolverInfo? ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        var face = (isBold, isItalic) switch
        {
            (true, true) => BoldItalic,
            (true, false) => Bold,
            (false, true) => Italic,
            _ => Regular
        };

        return new FontResolverInfo(face);
    }

    public byte[]? GetFont(string faceName)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Internal",
            "Assets",
            "Fonts",
            faceName + ".ttf");

        if (!File.Exists(path))
            throw new FileNotFoundException($"Font tidak ditemukan: {path}");

        return File.ReadAllBytes(path);
    }
}
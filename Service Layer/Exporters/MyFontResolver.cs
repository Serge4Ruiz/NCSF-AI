using PdfSharp.Fonts;
using System.IO;
using System;
using System.Reflection;
using System.Collections.Generic;

public class MyFontResolver : IFontResolver
{
	private static readonly string SystemFontsPath = "/System/Library/Fonts/Supplemental/";
	private static readonly string LocalFontsPath;

	static MyFontResolver()
	{
		var executableDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		LocalFontsPath = Path.Combine(executableDir, "Fonts");
	}

	public byte[] GetFont(string path)
	{
		return File.ReadAllBytes(path);
	}

	public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
	{
		string fontPath = ResolveFontPath(familyName, isBold, isItalic);
		if (fontPath != null && File.Exists(fontPath))
			return new FontResolverInfo(fontPath);
		throw new FileNotFoundException($"Font '{familyName}' (bold={isBold}, italic={isItalic}) not found.");
	}

	private string ResolveFontPath(string familyName, bool isBold, bool isItalic)
	{
		// Try system fonts first (macOS)
		if (Directory.Exists(SystemFontsPath))
		{
			string systemFont = GetSystemFontPath(familyName, isBold, isItalic);
			if (systemFont != null && File.Exists(systemFont))
				return systemFont;
		}

		// Fall back to local fonts
		string localFont = GetLocalFontPath(familyName);
		if (localFont != null && File.Exists(localFont))
			return localFont;

		return null;
	}

	private string GetSystemFontPath(string familyName, bool isBold, bool isItalic)
	{
		string baseName = familyName;
		string suffix = "";

		if (isBold && isItalic)
			suffix = " Bold Italic";
		else if (isBold)
			suffix = " Bold";
		else if (isItalic)
			suffix = " Italic";

		string fontFile = Path.Combine(SystemFontsPath, $"{baseName}{suffix}.ttf");
		if (File.Exists(fontFile))
			return fontFile;

		// Try without suffix
		fontFile = Path.Combine(SystemFontsPath, $"{baseName}.ttf");
		if (File.Exists(fontFile))
			return fontFile;

		return null;
	}

	private string GetLocalFontPath(string familyName)
	{
		var localMappings = new Dictionary<string, string>
		{
			{ "Times New Roman", "times.ttf" },
			{ "Arial", "ARIAL.TTF" },
			{ "Autography", "Autography.otf" },
			{ "Lucida Handwriting Italic", "Lucida.ttf" },
			{ "Verdana", "verdana.ttf" },
		};

		if (localMappings.TryGetValue(familyName, out var fontFileName))
			return Path.Combine(LocalFontsPath, fontFileName);

		return null;
	}
}
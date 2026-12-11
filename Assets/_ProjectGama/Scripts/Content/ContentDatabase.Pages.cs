using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Pages of the encyclopedia and popup pages: Content/pages/&lt;id&gt;.json.</summary>
    public static partial class ContentDatabase
    {
        public const string PagesFolder = "pages";

        private static Dictionary<string, PageDef> pages;

        public static IReadOnlyDictionary<string, PageDef> Pages
        {
            get
            {
                if (pages == null) Load();
                return pages;
            }
        }

        public static PageDef GetPage(string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("No page id given.");
            if (!Pages.TryGetValue(id, out var page))
                throw new KeyNotFoundException($"No page \"{id}\" in {Path.Combine(Root, PagesFolder)}.");
            return page;
        }

        private static Dictionary<string, PageDef> LoadPages(List<string> errors)
        {
            var result = new Dictionary<string, PageDef>();
            var dir = Path.Combine(Root, PagesFolder);
            if (!Directory.Exists(dir))
            {
                errors.Add($"Folder {dir} does not exist.");
                return result;
            }
            foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f, StringComparer.Ordinal))
            {
                var id = Path.GetFileNameWithoutExtension(file);
                try
                {
                    var page = ContentJson.Deserialize<PageDef>(File.ReadAllText(file)) ?? throw new ContentException("the file is empty.");
                    page.id = id;
                    for (var i = 0; i < page.sections.Count; i++)
                        if (page.sections[i] == null)
                            throw new ContentException($"sections[{i}] is null.");
                    result.Add(id, page);
                }
                catch (Exception e)
                {
                    errors.Add($"{PagesFolder}/{id}.json: {e.Message}");
                }
            }
            return result;
        }
    }
}

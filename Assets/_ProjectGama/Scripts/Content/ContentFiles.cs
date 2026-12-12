using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// Read-only access to the content tree by paths relative to its root ('/'-separated, such as "skills/heal.json").
    /// A folder root (the editor, desktop players, tests) is read from disk on every call, so edits show at the next load.
    /// An Android player's StreamingAssets live inside the APK (a jar:file://&lt;apk&gt;!/assets URL that System.IO cannot open),
    /// so a jar: root is read from the APK as a zip archive, once per run: the APK cannot change while the game runs.
    /// </summary>
    internal abstract class ContentFiles
    {
        public static ContentFiles Open(string root) =>
            root.StartsWith("jar:", StringComparison.Ordinal) ? ArchiveContentFiles.Get(root) : new FolderContentFiles(root);

        public abstract bool FileExists(string path);
        public abstract bool FolderExists(string folder);
        public abstract string ReadText(string path);

        /// <summary>The paths of the files in the folder (not in its subfolders) with the extension, in ordinal order.</summary>
        public abstract IEnumerable<string> Files(string folder, string extension);

        /// <summary>The names of the folder's subfolders, in ordinal order.</summary>
        public abstract IEnumerable<string> Folders(string folder);

        protected static string Join(string folder, string name) => folder.Length == 0 ? name : folder + "/" + name;
    }

    internal class FolderContentFiles : ContentFiles
    {
        private readonly string root;

        public FolderContentFiles(string root) => this.root = root;

        private string Full(string path) => Path.Combine(root, path);

        public override bool FileExists(string path) => File.Exists(Full(path));
        public override bool FolderExists(string folder) => Directory.Exists(Full(folder));
        public override string ReadText(string path) => File.ReadAllText(Full(path));

        public override IEnumerable<string> Files(string folder, string extension) =>
            Directory.GetFiles(Full(folder), "*" + extension).Select(Path.GetFileName)
                .OrderBy(f => f, StringComparer.Ordinal).Select(f => Join(folder, f));

        public override IEnumerable<string> Folders(string folder) =>
            Directory.GetDirectories(Full(folder)).Select(Path.GetFileName).OrderBy(d => d, StringComparer.Ordinal);
    }

    internal class ArchiveContentFiles : ContentFiles
    {
        private static ArchiveContentFiles loaded;

        private readonly string root;
        private readonly Dictionary<string, string> files = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly HashSet<string> folders = new HashSet<string>(StringComparer.Ordinal) { "" };

        public static ArchiveContentFiles Get(string root)
        {
            if (loaded == null || loaded.root != root) loaded = new ArchiveContentFiles(root);
            return loaded;
        }

        /// <summary>Reads every file under <paramref name="root"/>, a jar:file://&lt;archive&gt;!/&lt;folder&gt; URL.</summary>
        private ArchiveContentFiles(string root)
        {
            this.root = root;
            var separator = root.IndexOf("!/", StringComparison.Ordinal);
            if (separator < 0 || !root.StartsWith("jar:file://", StringComparison.Ordinal))
                throw new ContentException($"{root} is not a jar:file://<archive>!/<folder> URL.");
            var archivePath = root.Substring("jar:file://".Length, separator - "jar:file://".Length);
            var prefix = root.Substring(separator + 2).TrimEnd('/') + "/";

            using var archive = new ZipArchive(File.OpenRead(archivePath), ZipArchiveMode.Read);
            foreach (var entry in archive.Entries)
            {
                if (!entry.FullName.StartsWith(prefix, StringComparison.Ordinal) || entry.FullName.EndsWith("/")) continue;
                var path = entry.FullName.Substring(prefix.Length);
                using (var reader = new StreamReader(entry.Open()))
                    files.Add(path, reader.ReadToEnd());
                for (var slash = path.LastIndexOf('/'); slash > 0; slash = path.LastIndexOf('/', slash - 1))
                    folders.Add(path.Substring(0, slash));
            }
        }

        private static string Parent(string path)
        {
            var slash = path.LastIndexOf('/');
            return slash < 0 ? "" : path.Substring(0, slash);
        }

        public override bool FileExists(string path) => files.ContainsKey(path);
        public override bool FolderExists(string folder) => folders.Contains(folder);

        public override string ReadText(string path) =>
            files.TryGetValue(path, out var text) ? text : throw new FileNotFoundException($"Could not find file '{root}/{path}'.");

        public override IEnumerable<string> Files(string folder, string extension) =>
            files.Keys.Where(p => Parent(p) == folder && p.EndsWith(extension, StringComparison.Ordinal))
                .OrderBy(p => p, StringComparer.Ordinal);

        public override IEnumerable<string> Folders(string folder) =>
            folders.Where(f => f.Length > 0 && Parent(f) == folder).Select(f => f.Substring(folder.Length == 0 ? 0 : folder.Length + 1))
                .OrderBy(d => d, StringComparer.Ordinal);
    }
}

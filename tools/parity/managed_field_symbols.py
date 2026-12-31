"""Verify local field-control assembly IDs and source files before running a test."""
from hashlib import sha256
import subprocess

from annotated_routines import ROOT


REVISION = "999a448e642383ac27becbd99b747a622864db12"
DEC29 = "ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7"


def source_bytes(path, *, revision=None):
    """Pin each comparison independently, including controls of the older field build."""
    if revision is None:
        revision = REVISION
    if len(revision) != 40 or any(c not in "0123456789abcdef" for c in revision):
        raise ValueError("Use a full source revision")
    return subprocess.check_output(["git", "show", revision + ":" + path], cwd=ROOT)


def documents(build, paths, *, revision=None):
    """Write the build and one expected source hash per document to the C# preamble."""
    yield str(build)
    yield str(len(paths))
    for path in paths:
        yield path + " " + sha256(source_bytes(path, revision=revision)).hexdigest()


def current_documents(build, paths):
    """Check a fresh local build against its current source tree, including uncommitted changes."""
    yield str(build)
    yield str(len(paths))
    for path in paths:
        yield path + " " + sha256((ROOT / path).read_bytes()).hexdigest()


SYMBOL_CHECK = r"""
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;

string directory = Console.ReadLine();
const BindingFlags instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Static;

// Verify the assembly/symbol pairs and the individual documents before using the fixture.
var documents = new Dictionary<string, string>();
int documentCount = int.Parse(Console.ReadLine(), System.Globalization.CultureInfo.InvariantCulture);
for (int i = 0; i < documentCount; i++)
{
    string[] pair = Console.ReadLine().Split(' ');
    documents.Add(pair[0], pair[1]);
}
foreach (var group in documents.GroupBy(p => p.Key.Split('/')[0]))
{
    string stem = Path.Combine(directory, group.Key);
    using var pe = new PEReader(File.OpenRead(stem + ".dll"));
    using var pdb = MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(stem + ".pdb"));
    var meta = pdb.GetMetadataReader();
    var id = new BlobContentId(meta.DebugMetadataHeader.Id);
    if (!pe.ReadDebugDirectory().Any(entry => entry.Type == DebugDirectoryEntryType.CodeView &&
        pe.ReadCodeViewDebugDirectoryData(entry).Guid == id.Guid && entry.Stamp == id.Stamp))
        throw new InvalidDataException("Assembly mismatch " + group.Key);
    foreach (var file in group)
    {
        var doc = meta.Documents.Select(handle => meta.GetDocument(handle))
            .Single(d => meta.GetString(d.Name).Replace('\\', '/').EndsWith("/" + file.Key, StringComparison.Ordinal));
        if (!Convert.ToHexString(meta.GetBlobBytes(doc.Hash)).Equals(file.Value, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Source mismatch " + file.Key);
    }
}

AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string file = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(file) ? context.LoadFromAssemblyPath(file) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
"""


def sandbox_documents(build, paths, *, revision=None):
    """Include the linked module factory in addition to the test project's own sources."""
    if not any(path.startswith("XSharp.Tests/") for path in paths):
        raise ValueError("Verify the assembly and symbols for XSharp.Tests first")
    yield from documents(build, paths, revision=revision)
    yield sha256(source_bytes("XSharp.LevelSandbox/SandboxContent.cs", revision=revision)).hexdigest()


SANDBOX_CHECK = SYMBOL_CHECK + r"""
// SandboxContent.cs is linked into the test assembly from a different project.
using (var reader = MetadataReaderProvider.FromPortablePdbStream(
    File.OpenRead(Path.Combine(directory, "XSharp.Tests.pdb"))))
{
    var meta = reader.GetMetadataReader();
    var doc = meta.Documents.Select(h => meta.GetDocument(h)).Single(d =>
        meta.GetString(d.Name).Replace('\\','/').EndsWith("/XSharp.LevelSandbox/SandboxContent.cs", StringComparison.Ordinal));
    if (!Convert.ToHexString(meta.GetBlobBytes(doc.Hash)).Equals(Console.ReadLine(), StringComparison.OrdinalIgnoreCase))
        throw new InvalidDataException("Sandbox module registration changed");
}
"""

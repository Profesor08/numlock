using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.IO;
using System.Resources;
using System.Resources.Tools;
using System.Text;
using Microsoft.CSharp;

internal static class ResourceGen
{
    private static int Main(string[] args)
    {
        if (args.Length != 4)
        {
            Console.Error.WriteLine("Usage: ResourceGen <input.resx> <namespace> <output.resources> <output.cs>");
            return 1;
        }

        string resxPath = args[0];
        string codeNamespace = args[1];
        string className = Path.GetFileNameWithoutExtension(resxPath);

        var entries = new Hashtable();
        using (var reader = new ResXResourceReader(resxPath))
        using (var writer = new ResourceWriter(args[2]))
        {
            foreach (DictionaryEntry entry in reader)
            {
                entries.Add(entry.Key, entry.Value);
                writer.AddResource((string)entry.Key, entry.Value);
            }
        }

        using (var provider = new CSharpCodeProvider())
        using (var output = new StreamWriter(args[3], false, Encoding.UTF8))
        {
            string[] invalidKeys;
            var unit = StronglyTypedResourceBuilder.Create(
                entries, className, codeNamespace, provider, true, out invalidKeys);

            if (invalidKeys.Length > 0)
            {
                Console.Error.WriteLine("Invalid resource names: " + string.Join(", ", invalidKeys));
                return 1;
            }

            provider.GenerateCodeFromCompileUnit(unit, output, new CodeGeneratorOptions());
        }

        return 0;
    }
}

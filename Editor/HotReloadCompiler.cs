using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace UnityHotReload.Editor
{
    /// <summary>
    /// Handles compilation of changed C# files using Roslyn.
    /// </summary>
    public class HotReloadCompiler
    {
        private readonly Dictionary<string, MetadataReference> referenceCache = new Dictionary<string, MetadataReference>();

        /// <summary>
        /// Compiles the given source files and returns the compiled assembly bytes.
        /// </summary>
        public CompilationResult Compile(IEnumerable<string> sourceFiles, string assemblyName = "HotReloadAssembly")
        {
            try
            {
                var syntaxTrees = new List<SyntaxTree>();

                foreach (var file in sourceFiles)
                {
                    if (!File.Exists(file))
                    {
                        Debug.LogWarning($"[Hot Reload] Source file not found: {file}");
                        continue;
                    }

                    try
                    {
                        var source = File.ReadAllText(file);
                        var syntaxTree = CSharpSyntaxTree.ParseText(source, path: file);
                        syntaxTrees.Add(syntaxTree);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"[Hot Reload] Failed to parse {file}: {e.Message}");
                    }
                }

                if (syntaxTrees.Count == 0)
                {
                    return CompilationResult.Failure("No valid source files to compile");
                }

                var references = GetReferences();

                var compilation = CSharpCompilation.Create(
                    assemblyName,
                    syntaxTrees,
                    references,
                    new CSharpCompilationOptions(
                        OutputKind.DynamicallyLinkedLibrary,
                        optimizationLevel: OptimizationLevel.Debug,
                        allowUnsafe: true,
                        platform: Platform.AnyCpu
                    )
                );

                using (var peStream = new MemoryStream())
                using (var pdbStream = new MemoryStream())
                {
                    var emitOptions = new EmitOptions(
                        debugInformationFormat: DebugInformationFormat.PortablePdb
                    );

                    var emitResult = compilation.Emit(peStream, pdbStream, options: emitOptions);

                    if (!emitResult.Success)
                    {
                        var errors = emitResult.Diagnostics
                            .Where(d => d.Severity == DiagnosticSeverity.Error)
                            .Select(d => d.ToString())
                            .ToList();

                        var errorMessage = string.Join("\n", errors);
                        Debug.LogError($"[Hot Reload] Compilation failed:\n{errorMessage}");

                        return CompilationResult.Failure(errorMessage);
                    }

                    peStream.Seek(0, SeekOrigin.Begin);
                    pdbStream.Seek(0, SeekOrigin.Begin);

                    if (HotReloadSettings.Instance.VerboseLogging)
                    {
                        Debug.Log($"[Hot Reload] Successfully compiled {syntaxTrees.Count} files");
                    }

                    return CompilationResult.Success(
                        peStream.ToArray(),
                        pdbStream.ToArray(),
                        syntaxTrees.Select(t => t.FilePath).ToList()
                    );
                }
            }
            catch (Exception e)
            {
                var errorMessage = $"Compilation exception: {e.Message}\n{e.StackTrace}";
                Debug.LogError($"[Hot Reload] {errorMessage}");
                return CompilationResult.Failure(errorMessage);
            }
        }

        private List<MetadataReference> GetReferences()
        {
            var references = new List<MetadataReference>();

            // Get Unity assemblies
            var unityAssemblies = CompilationPipeline.GetAssemblies();

            foreach (var assembly in unityAssemblies)
            {
                // Add the assembly itself
                if (File.Exists(assembly.outputPath))
                {
                    references.Add(GetOrCreateReference(assembly.outputPath));
                }

                // Add assembly references
                foreach (var reference in assembly.allReferences)
                {
                    if (File.Exists(reference))
                    {
                        references.Add(GetOrCreateReference(reference));
                    }
                }
            }

            // Add core .NET references
            var dotnetRefs = new[]
            {
                typeof(object).Assembly.Location, // mscorlib/System.Private.CoreLib
                typeof(Enumerable).Assembly.Location, // System.Core/System.Linq
                typeof(System.Collections.Generic.List<>).Assembly.Location,
                Assembly.Load("netstandard").Location,
                Assembly.Load("System.Runtime").Location,
            };

            foreach (var location in dotnetRefs)
            {
                if (!string.IsNullOrEmpty(location) && File.Exists(location))
                {
                    references.Add(GetOrCreateReference(location));
                }
            }

            // Add currently loaded assemblies
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    if (!assembly.IsDynamic && !string.IsNullOrEmpty(assembly.Location))
                    {
                        references.Add(GetOrCreateReference(assembly.Location));
                    }
                }
                catch
                {
                    // Skip assemblies we can't load
                }
            }

            // Remove duplicates
            return references.Distinct().ToList();
        }

        private MetadataReference GetOrCreateReference(string path)
        {
            if (!referenceCache.TryGetValue(path, out var reference))
            {
                reference = MetadataReference.CreateFromFile(path);
                referenceCache[path] = reference;
            }
            return reference;
        }

        public class CompilationResult
        {
            public bool IsSuccess { get; private set; }
            public byte[] AssemblyBytes { get; private set; }
            public byte[] PdbBytes { get; private set; }
            public List<string> CompiledFiles { get; private set; }
            public string ErrorMessage { get; private set; }

            public static CompilationResult Success(byte[] assemblyBytes, byte[] pdbBytes, List<string> compiledFiles)
            {
                return new CompilationResult
                {
                    IsSuccess = true,
                    AssemblyBytes = assemblyBytes,
                    PdbBytes = pdbBytes,
                    CompiledFiles = compiledFiles
                };
            }

            public static CompilationResult Failure(string errorMessage)
            {
                return new CompilationResult
                {
                    IsSuccess = false,
                    ErrorMessage = errorMessage
                };
            }
        }
    }
}

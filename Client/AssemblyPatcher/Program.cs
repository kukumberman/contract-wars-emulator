using System;
using System.IO;
using Mono.Cecil;

namespace AssemblyPatcher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 4)
            {
                var executable = AppDomain.CurrentDomain.FriendlyName;

                Console.WriteLine(
                    $"Usage: {executable} <inputPath:string> <outputPath:string> <otherAssemblyName:string> <databaseIP:string>"
                );

                return;
            }

            string inputPath = args[0];
            string outputPath = args[1];
            string otherAssemblyName = args[2];
            string databaseIP = args[3];

            var assemblyResolver = new DefaultAssemblyResolver();
            assemblyResolver.AddSearchDirectory(Path.GetDirectoryName(inputPath));

            var readerParameters = new ReaderParameters() { AssemblyResolver = assemblyResolver };

            var assembly = AssemblyDefinition.ReadAssembly(inputPath, readerParameters);

            new UseLocalHostCommand(databaseIP).Execute(assembly);

            var command = new AddVisibilityAttributeCommand(otherAssemblyName);

            if (command.Execute(assembly))
            {
                assembly.Write(outputPath);

                Console.WriteLine("Added attribute and written to disk");
            }
            else
            {
                Console.WriteLine("Attribute already exists, modification is not required");
            }
        }
    }
}

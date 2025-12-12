using System.Linq;
using Mono.Cecil;

namespace AssemblyPatcher
{
    internal class AddVisibilityAttributeCommand
    {
        private readonly string _otherAssemblyName;

        public AddVisibilityAttributeCommand(string otherAssemblyName)
        {
            _otherAssemblyName = otherAssemblyName;
        }

        public bool Execute(AssemblyDefinition assemblyDef)
        {
            var module = assemblyDef.MainModule;

            var mscorlibRef = module.AssemblyReferences.First(r => r.Name == "mscorlib");

            var mscorlib = module.AssemblyResolver.Resolve(mscorlibRef);

            var attributeType = mscorlib.MainModule.Types.First(t =>
                t.FullName == "System.Runtime.CompilerServices.InternalsVisibleToAttribute"
            );

            var existingAttributes = assemblyDef
                .CustomAttributes.Where(x => x.AttributeType.FullName == attributeType.FullName)
                .ToArray();

            var existingAttribute = existingAttributes.FirstOrDefault(x =>
                x.ConstructorArguments[0].Type == module.TypeSystem.String
                && (string)x.ConstructorArguments[0].Value == _otherAssemblyName
            );

            if (existingAttribute != null)
            {
                return false;
            }

            var attributeConstructor = attributeType.Methods.First(x => x.IsConstructor);
            var attributeConstructorRef = module.ImportReference(attributeConstructor);

            var customAttribute = new CustomAttribute(attributeConstructorRef);

            customAttribute.ConstructorArguments.Add(
                new CustomAttributeArgument(module.TypeSystem.String, _otherAssemblyName)
            );

            assemblyDef.CustomAttributes.Add(customAttribute);

            return true;
        }
    }
}

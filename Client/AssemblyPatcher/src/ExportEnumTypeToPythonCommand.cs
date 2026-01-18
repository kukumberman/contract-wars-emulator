using System.IO;
using System.Linq;
using System.Text;
using Mono.Cecil;

// https://www.geeksforgeeks.org/python/enum-in-python/

/*
from enum import Enum

class Season(Enum):
    SPRING = 1
    SUMMER = 2
    AUTUMN = 3
    WINTER = 4

print(Season.SUMMER)
print(Season.SUMMER.name)
print(Season.SUMMER.value)
*/

namespace AssemblyPatcher
{
    internal class ExportEnumTypeToPythonCommand
    {
        private static readonly string s_fmtHeader = "class {0}(Enum):";
        private static readonly string s_fmtEntry = "    {0} = {1} # {2}";

        private readonly string _typeName;

        public ExportEnumTypeToPythonCommand(string typeName)
        {
            _typeName = typeName;
        }

        public void Execute(AssemblyDefinition assemblyDef)
        {
            var type = assemblyDef.MainModule.Types.First(x => x.FullName == _typeName && x.IsEnum);

            var sb = new StringBuilder();

            sb.AppendLine("from enum import Enum");
            sb.AppendLine();
            sb.AppendLine(string.Format(s_fmtHeader, type.Name));

            foreach (var field in type.Fields)
            {
                // Skip the special 'value__' field
                if (!field.IsStatic)
                    continue;

                var name = field.Name;
                var value = (int)field.Constant;
                var valueHex = string.Format("0x{0:X}", value);

                var line = string.Format(s_fmtEntry, name, value, valueHex);

                sb.AppendLine(line);
            }

            var text = sb.ToString();

            var path = Path.GetFullPath($"./{type.Name}.py");
            File.WriteAllText(path, text);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace AssemblyPatcher
{
    internal class PrintHtmlLayerCallsCommand
    {
        public void Execute(AssemblyDefinition assemblyDef)
        {
            var module = assemblyDef.MainModule;

            foreach (var typeDef in module.Types.OrderBy(x => x.Name))
            {
                VisitType(typeDef);
            }
        }

        private void VisitType(TypeDefinition typeDef)
        {
            foreach (var childTypeDef in typeDef.NestedTypes)
            {
                VisitType(childTypeDef);
            }

            foreach (var methodDef in typeDef.Methods)
            {
                VisitMethod(methodDef);
            }
        }

        private void VisitMethod(MethodDefinition methodDef)
        {
            if (!methodDef.HasBody)
            {
                return;
            }

            var instructions = methodDef.Body.Instructions;

            foreach (var instr in instructions)
            {
                if (instr.OpCode.Code == Code.Call)
                {
                    var calledMethodRef = (MethodReference)instr.Operand;

                    if (calledMethodRef.DeclaringType.FullName == "HtmlLayer")
                    {
                        var str1 = string.Format(
                            "{0}::{1}",
                            methodDef.DeclaringType.Name,
                            methodDef.Name
                        );
                        var str2 = string.Format(
                            "\t{0}::{1}",
                            calledMethodRef.DeclaringType.Name,
                            calledMethodRef.Name
                        );
                        Console.WriteLine(str1);
                        Console.WriteLine(str2);
                    }
                }
            }
        }
    }
}

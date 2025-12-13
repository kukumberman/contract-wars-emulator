using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace AssemblyPatcher
{
    internal class UseLocalHostCommand
    {
        private string _databaseIP;

        public UseLocalHostCommand(string databaseIP)
        {
            _databaseIP = databaseIP;
        }

        public void Execute(AssemblyDefinition assemblyDef)
        {
            var type_Globals = assemblyDef.MainModule.GetType("Globals");
            var method_InitDownloadGlobals = type_Globals.Methods.First(x =>
                x.Name == "InitDownloadGlobals"
            );

            var getter_Instance = type_Globals.Methods.First(x => x.Name == "get_I");
            var setter_url = type_Globals.Methods.First(x => x.Name == "set_databaseIP");

            var il = method_InitDownloadGlobals.Body.GetILProcessor();

            var instructions = new List<Instruction>()
            {
                il.Create(OpCodes.Call, getter_Instance),
                il.Create(OpCodes.Ldstr, _databaseIP),
                il.Create(OpCodes.Callvirt, setter_url),
            };

            var firstInstruction = il.Body.Instructions[0];

            foreach (var instruction in instructions)
            {
                il.InsertBefore(firstInstruction, instruction);
            }
        }
    }
}

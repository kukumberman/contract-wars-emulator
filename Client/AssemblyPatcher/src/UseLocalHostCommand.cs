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
            var module = assemblyDef.MainModule;

            var type_Globals = module.GetType("Globals");
            var method_InitDownloadGlobals = type_Globals.Methods.First(x =>
                x.Name == "InitDownloadGlobals"
            );

            var getter_Instance = type_Globals.Methods.First(x => x.Name == "get_I");
            var setter_url = type_Globals.Methods.First(x => x.Name == "set_databaseIP");

            var il = method_InitDownloadGlobals.Body.GetILProcessor();

            /*
            Following instructions produces this line of code:
            
            Globals.I.databaseIP = "localhost:5555"
            */

            //var instructions = new List<Instruction>()
            //{
            //    il.Create(OpCodes.Call, getter_Instance),
            //    il.Create(OpCodes.Ldstr, _databaseIP),
            //    il.Create(OpCodes.Callvirt, setter_url),
            //};

            var firstInstruction = il.Body.Instructions[0];

            var mscorlibRef = module.AssemblyReferences.First(x => x.Name == "mscorlib");
            var mscorlib = module.AssemblyResolver.Resolve(mscorlibRef);

            var type_File = mscorlib.MainModule.Types.First(x => x.FullName == "System.IO.File");
            var method_Exists = type_File.Methods.First(x => x.Name == "Exists");
            var method_ReadAllText = type_File.Methods.First(x =>
                x.Name == "ReadAllText" && x.Parameters.Count == 1
            );

            var method_Trim = module
                .TypeSystem.String.Resolve()
                .Methods.First(x => x.Name == "Trim" && x.Parameters.Count == 0);

            var methodRef_Exists = module.ImportReference(method_Exists);
            var methodRef_ReadAllText = module.ImportReference(method_ReadAllText);
            var methodRef_Trim = module.ImportReference(method_Trim);

            var filename = "emulator.txt";

            /*
            Following instructions produces these lines of code:
            
            if (File.Exists("emulator.txt"))
            {
                Globals.I.databaseIP = File.ReadAllText("emulator.txt").Trim();
            }
            */
            var instructions = new List<Instruction>()
            {
                Instruction.Create(OpCodes.Ldstr, filename),
                Instruction.Create(OpCodes.Call, methodRef_Exists),
                Instruction.Create(OpCodes.Brfalse, firstInstruction),
                Instruction.Create(OpCodes.Call, getter_Instance),
                Instruction.Create(OpCodes.Ldstr, filename),
                Instruction.Create(OpCodes.Call, methodRef_ReadAllText),
                Instruction.Create(OpCodes.Callvirt, methodRef_Trim),
                Instruction.Create(OpCodes.Callvirt, setter_url),
            };

            foreach (var instruction in instructions)
            {
                il.InsertBefore(firstInstruction, instruction);
            }
        }
    }
}

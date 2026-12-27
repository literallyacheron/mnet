// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
// INCLUDE THE XML FILE: PLACE IT AT C:\Program Data\MNET\LibraryMNET\_netraven. ELSE IT WILL NOT WORK
using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Pipes;

namespace MNET.NetRaven.VTTPS
{
    public class TalkTo
    {
        public async Task InitClient(int Port)
        {
            using var MainLI = new NamedPipeClientStream(".", Port.ToString(), PipeDirection.InOut, PipeOptions.Asynchronous);
            await MainLI.ConnectAsync(7500);
            using var Read = new StreamReader(MainLI);
            using var Write = new StreamWriter(MainLI) { AutoFlush = true };
            await Write.WriteLineAsync("INIT");
            Console.WriteLine(await Read.ReadLineAsync());
        }


    }
}

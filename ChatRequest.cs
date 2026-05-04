using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Interfaccia_Gemini
{
    internal class ChatRequest
    {
        public Content[] Contents;
        public ChatRequest(Content[] contents) 
        {
            if (contents.Length <= 0) throw new ArgumentOutOfRangeException("Contents length cant be 0 or negative. Out of bounds.");
            Contents=contents;
        }
    }
}

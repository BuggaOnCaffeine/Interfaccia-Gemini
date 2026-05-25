using System;

namespace Gemini_UI_API
{
    public class ChatRequest
    {
        public Content[] Contents { get; set; }
        public ChatRequest(Content[] contents)
        {
            if (contents.Length <= 0) throw new ArgumentOutOfRangeException("Contents vuoto.");
            Contents = contents;
        }
    }
}
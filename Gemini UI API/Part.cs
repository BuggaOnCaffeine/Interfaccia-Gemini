using System;

namespace Gemini_UI_API
{
    public class Part
    {
        public string Text { get; set; }

        public Part(string text)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(text))
                throw new ArgumentNullException("Il testo non può essere vuoto.");
            Text = text;
        }
    }
}

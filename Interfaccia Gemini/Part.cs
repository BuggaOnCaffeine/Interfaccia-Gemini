using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Interfaccia_Gemini
{
    internal class Part
    {

        private string _text;
        public string Text
        {
            get 
            {
                return _text;
            }
            set
            {
                _text = value; 
            }
        }
        public Part(string text)
        {
            if(string.IsNullOrEmpty(text)||string.IsNullOrWhiteSpace(text))throw new ArgumentNullException("Text can't be Blank, Null, or Empty.");
            Text = text;
        }
    }
}

using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Interfaccia_Gemini
{
    internal class Content
    {
        private string _role;
        public string Role
        {
            get
            {
                return _role;
            }
            set
            {
                _role = value;
            }
        }
        public Part[] Parts;
        public Content(string role, string initParts)
        {
            if (string.IsNullOrEmpty(role) || string.IsNullOrWhiteSpace(role)) { throw new ArgumentNullException("Role string can't be Blank, Null, or Empty."); }
            if (string.IsNullOrEmpty(initParts)) { throw new ArgumentNullException("initParts string can't be Blank, Null, or Empty."); }
            Role = role;
            Parts = new Part[] { new Part(initParts) };
        }

    }
}

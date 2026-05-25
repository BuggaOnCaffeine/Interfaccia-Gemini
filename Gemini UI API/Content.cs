using System;
using System.Text.Json.Serialization;

namespace Gemini_UI_API
{
    public class Content
    {
        public string Role { get; set; }
        public Part[] Parts { get; set; }

        // Questa proprietà serve a WPF e LINQ, ma viene ignorata nel JSON per Gemini
        [JsonIgnore]
        public string DisplayText
        {
            get => Parts != null && Parts.Length > 0 ? Parts[0].Text : string.Empty;
            set
            {
                if (Parts != null && Parts.Length > 0)
                    Parts[0].Text = value;
            }
        }

        public Content(string role, string text)
        {
            if (string.IsNullOrEmpty(role)) throw new ArgumentNullException("Role nullo.");
            Role = role;
            Parts = new Part[] { new Part(text) };
        }
    }
}
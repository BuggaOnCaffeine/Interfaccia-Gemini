using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Interfaccia_Gemini
{
    internal class History
    {

        private Content[] _contents;
        private int _insertIndex = 0;
        private bool _full = false;
        public Content[] Contents
        {
            get
            {
                if (!_full)
                {
                    Content[] res = new Content[_insertIndex];
                    for (int i = 0; i < _insertIndex; i++) res[i] = _contents[i];
                    return res;
                }

                Content[] result = new Content[_contents.Length];
                int counter = 0;

                for (int i = _insertIndex; i < _contents.Length; i++)
                {
                    result[counter++] = _contents[i];
                }

                for (int i = 0; i < _insertIndex; i++)
                {
                    result[counter++] = _contents[i];
                }

                return result;
            }
        }

        public History(int contentsSize)
        {
            if (contentsSize <= 0){ throw new ArgumentOutOfRangeException("contentsSize can't be negative or 0."); }
            _contents = new Content[contentsSize];
        }

        public void Add(Content content)
        {
            _contents[_insertIndex] = content;
            _insertIndex++;
            if (_insertIndex >= _contents.Length)
            {
                _insertIndex = 0;
                _full = true;
            }
        }

    }
}

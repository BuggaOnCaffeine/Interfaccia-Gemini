using System;
using System.Collections.Generic;

namespace Gemini_UI_API
{
    public class History
    {
        private Content[] _contents;
        private int _insertIndex = 0;
        private bool _full = false;
        private int _maxSize;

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
                for (int i = _insertIndex; i < _contents.Length; i++) result[counter++] = _contents[i];
                for (int i = 0; i < _insertIndex; i++) result[counter++] = _contents[i];
                return result;
            }
        }

        public History(int contentsSize)
        {
            _maxSize = contentsSize;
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

        // Metodo fondamentale per salvare la cronologia modificata
        public void ResetHistory(List<Content> newContents)
        {
            _contents = new Content[_maxSize];
            _insertIndex = 0;
            _full = false;

            foreach (var item in newContents)
            {
                Add(item);
            }
        }
    }
}
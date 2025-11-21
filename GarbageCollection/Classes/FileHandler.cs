using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollection.Classes
{
    internal class FileHandler : IDisposable
    {
        private string _fileName;

        public FileHandler(string fileName)
        {
            _fileName = fileName;
            Console.WriteLine($"[ОТКРЫТ ФАЙЛ: {_fileName}]");
        }

        public void Dispose()
        {
            Console.WriteLine($"[ЗАКРЫТ ФАЙЛ: {_fileName}]");
        }
        public override string ToString() => _fileName;

        ~FileHandler()
        {
            Dispose();
        }
    }
}

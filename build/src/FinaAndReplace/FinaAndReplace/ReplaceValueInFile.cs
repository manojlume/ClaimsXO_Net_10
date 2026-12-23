using Microsoft.Build.Utilities;
using System.IO;
using Task = Microsoft.Build.Utilities.Task;

namespace FinaAndReplace
{
    public class ReplaceValueInFile : Task
    {
        public string Filename { get; set; }

        public string FindWord { get; set; }

        public string ReplaceWithWord { get; set; }

        public override bool Execute()
        {
            File.WriteAllText(this.Filename, File.ReadAllText(this.Filename).Replace(this.FindWord, this.ReplaceWithWord));
            return true;
        }
    }
}

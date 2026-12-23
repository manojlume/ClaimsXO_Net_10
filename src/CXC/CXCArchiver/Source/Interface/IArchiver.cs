
namespace CXCArchiver.Source.Interface
{
    public interface IArchiver
    {
        bool Archive(string sourceFileNameWithPath, string targetFolderName, bool removeSourceFile = true);
        bool Archive(string sourceFileNameWithPath, string targetFileName, string targetFolderName, bool removeSourceFile = true);
        bool Retrieve(string sourceFileNameWithPath, string targetFileName, string targetFolderName);
    }
}

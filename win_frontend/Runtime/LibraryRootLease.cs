using System;
using System.IO;

namespace SuzuEmojy.Windows;

// An exclusive OS file handle arbitrates the same physical data directory
// across Windows login sessions. Never unlink the lock file: another process
// may already be opening that path. Process termination releases the handle.
internal static class LibraryRootLease
{
    internal static FileStream Acquire(string data)
    {
        var root = RuntimePrimitives.ExistingPath(Directory.CreateDirectory(data).FullName);
        var path = Path.Combine(root, ".suzu-library.lock");
        RuntimePrimitives.EnsureNotReparse(path);
        try { return new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); }
        catch (IOException error)
        {
            throw new IOException("无法独占图库目录，请关闭正在使用同一图库的其他实例后重试。", error);
        }
    }
}

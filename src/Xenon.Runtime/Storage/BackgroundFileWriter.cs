using System.Collections.Concurrent;

namespace Xenon.Runtime.Storage;

/// <summary>
/// Dedicated background I/O writer so disk writes never block the Rust server main thread.
/// </summary>
public static class BackgroundFileWriter
{
    private readonly struct WriteOp
    {
        public string Path { get; }
        public string Content { get; }
        public bool Append { get; }
        public ManualResetEventSlim? DoneSignal { get; }

        public WriteOp(string path, string content, bool append, ManualResetEventSlim? doneSignal = null)
        {
            Path = path;
            Content = content;
            Append = append;
            DoneSignal = doneSignal;
        }
    }

    private static readonly BlockingCollection<WriteOp> Queue = new();
    private static readonly Thread WorkerThread = StartWorker();

    private static Thread StartWorker()
    {
        var t = new Thread(ProcessQueue)
        {
            Name = "Xenon.BackgroundIO",
            IsBackground = true
        };
        t.Start();
        return t;
    }

    public static void EnqueueWrite(string path, string content)
    {
        _ = WorkerThread;
        Queue.Add(new WriteOp(path, content, append: false));
    }

    public static void EnqueueAppend(string path, string content)
    {
        _ = WorkerThread;
        Queue.Add(new WriteOp(path, content, append: true));
    }

    public static void Flush(int timeoutMs = 5000)
    {
        using var done = new ManualResetEventSlim(false);
        Queue.Add(new WriteOp(string.Empty, string.Empty, append: false, doneSignal: done));
        done.Wait(timeoutMs);
    }

    private static void ProcessQueue()
    {
        foreach (var op in Queue.GetConsumingEnumerable())
        {
            if (op.DoneSignal is not null)
            {
                op.DoneSignal.Set();
                continue;
            }

            try
            {
                var dir = Path.GetDirectoryName(op.Path);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                if (op.Append)
                    File.AppendAllText(op.Path, op.Content);
                else
                    File.WriteAllText(op.Path, op.Content);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Xenon] Background I/O error ({op.Path}): {ex.Message}");
            }
        }
    }
}

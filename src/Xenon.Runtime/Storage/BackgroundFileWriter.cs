using System.Collections.Concurrent;
using System.Text;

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
        foreach (var first in Queue.GetConsumingEnumerable())
        {
            if (first.DoneSignal is not null)
            {
                first.DoneSignal.Set();
                continue;
            }

            try
            {
                var dir = Path.GetDirectoryName(first.Path);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                if (first.Append)
                {
                    // Coalesce consecutive log appends for the same file into a single syscall
                    var sb = new StringBuilder(first.Content);
                    WriteOp? deferred = null;
                    while (Queue.TryTake(out var next))
                    {
                        if (next.Append && string.Equals(next.Path, first.Path, StringComparison.OrdinalIgnoreCase))
                        {
                            sb.Append(next.Content);
                            continue;
                        }
                        deferred = next;
                        break;
                    }

                    File.AppendAllText(first.Path, sb.ToString());

                    if (deferred is WriteOp d)
                    {
                        ExecuteSingle(d);
                    }
                }
                else
                {
                    File.WriteAllText(first.Path, first.Content);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Xenon] Background I/O error ({first.Path}): {ex.Message}");
            }
        }
    }

    private static void ExecuteSingle(WriteOp op)
    {
        if (op.DoneSignal is not null)
        {
            op.DoneSignal.Set();
            return;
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

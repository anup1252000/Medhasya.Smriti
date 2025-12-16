using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Infrastructure.Optimization;

/// <summary>
/// Memory optimization service for efficient resource management.
/// </summary>
public interface IMemoryOptimizationService
{
    /// <summary>Clear large object heap.</summary>
    void ClearLargeObjectHeap();

    /// <summary>Compact memory.</summary>
    void CompactMemory();

    /// <summary>Get memory statistics.</summary>
    MemoryStatistics GetMemoryStatistics();

    /// <summary>Trim working set.</summary>
    void TrimWorkingSet();
}

/// <summary>
/// Memory statistics.
/// </summary>
public class MemoryStatistics
{
   public long TotalMemoryBytes { get; set; }
    public long ManagedMemoryBytes { get; set; }
    public long UnmanagedMemoryBytes { get; set; }
    public int Gen0Collections { get; set; }
    public int Gen1Collections { get; set; }
    public int Gen2Collections { get; set; }
    public DateTime CapturedAt { get; set; }
}

/// <summary>
/// Implementation of memory optimization service.
/// </summary>
public class MemoryOptimizationService : IMemoryOptimizationService
{
    private readonly ILogger<MemoryOptimizationService> _logger;
    private static readonly object _lockObject = new();

    public MemoryOptimizationService(ILogger<MemoryOptimizationService> logger)
    {
        _logger = logger;
  }

    public void ClearLargeObjectHeap()
    {
  lock (_lockObject)
        {
    GC.Collect(2);
      GC.WaitForPendingFinalizers();
  GC.Collect();
   _logger.LogInformation("Large object heap cleared");
        }
    }

    public void CompactMemory()
    {
        lock (_lockObject)
      {
    GC.Collect();
     GC.WaitForPendingFinalizers();
       GC.Collect();
_logger.LogInformation("Memory compacted");
        }
}

 public MemoryStatistics GetMemoryStatistics()
    {
        return new MemoryStatistics
  {
     TotalMemoryBytes = GC.GetTotalMemory(false),
     ManagedMemoryBytes = GC.GetTotalMemory(false),
            Gen0Collections = GC.CollectionCount(0),
   Gen1Collections = GC.CollectionCount(1),
        Gen2Collections = GC.CollectionCount(2),
         CapturedAt = DateTime.UtcNow
      };
    }

   public void TrimWorkingSet()
  {
 lock (_lockObject)
        {
     try
        {
    GC.Collect();
            GC.WaitForPendingFinalizers();
           GC.Collect();

      // Trim working set (platform specific)
if (OperatingSystem.IsWindows())
 {
   // Windows-specific trimming
  var process = System.Diagnostics.Process.GetCurrentProcess();
         process.MaxWorkingSet = (IntPtr)((long)process.MaxWorkingSet / 2);
           process.MaxWorkingSet = (IntPtr)((long)process.MaxWorkingSet * 2);
          }

       _logger.LogInformation("Working set trimmed");
           }
        catch (Exception ex)
        {
    _logger.LogError(ex, "Error trimming working set");
        }
    }
    }
}

/// <summary>
/// Batch processing helper for optimized database operations.
/// </summary>
public class BatchProcessor<T>
{
private readonly ConcurrentQueue<T> _queue;
    private readonly int _batchSize;
    private readonly Func<List<T>, Task> _processBatch;
    private readonly ILogger<BatchProcessor<T>> _logger;
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly Task _processingTask;

    public BatchProcessor(int batchSize, Func<List<T>, Task> processBatch, ILogger<BatchProcessor<T>> logger)
    {
 _queue = new ConcurrentQueue<T>();
        _batchSize = batchSize;
        _processBatch = processBatch;
      _logger = logger;
        _cancellationTokenSource = new CancellationTokenSource();
        _processingTask = ProcessBatchesAsync(_cancellationTokenSource.Token);
    }

    public void Enqueue(T item)
    {
        _queue.Enqueue(item);
    }

    public async Task FlushAsync()
    {
     while (_queue.TryDequeue(out _)) { }
        await _processingTask;
    }

    private async Task ProcessBatchesAsync(CancellationToken cancellationToken)
    {
        try
   {
            while (!cancellationToken.IsCancellationRequested)
            {
        if (_queue.Count >= _batchSize)
    {
    var batch = new List<T>();
      while (batch.Count < _batchSize && _queue.TryDequeue(out var item))
          {
  batch.Add(item);
         }

          if (batch.Count > 0)
 {
    await _processBatch(batch);
          }
           }

            await Task.Delay(100, cancellationToken);
          }
        }
        catch (OperationCanceledException)
        {
        _logger.LogInformation("Batch processor cancelled");
        }
    }
}

/// <summary>
/// Object pooling for frequently created objects to reduce GC pressure.
/// </summary>
public class ObjectPool<T> where T : class, new()
{
    private readonly ConcurrentBag<T> _objects;
    private readonly Func<T> _objectGenerator;
    private readonly int _maxPoolSize;

    public ObjectPool(int maxPoolSize = 100, Func<T>? objectGenerator = null)
    {
        _objects = new ConcurrentBag<T>();
      _objectGenerator = objectGenerator ?? (() => new T());
 _maxPoolSize = maxPoolSize;
    }

    public T Rent()
    {
        return _objects.TryTake(out var item) ? item : _objectGenerator();
    }

    public void Return(T item)
{
        if (_objects.Count < _maxPoolSize)
  {
        _objects.Add(item);
        }
    }

    public void Clear()
  {
        while (_objects.TryTake(out _)) { }
    }
}

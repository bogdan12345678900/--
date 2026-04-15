// //                                                    1
// int N = 100;
// double[,] A = new double[N, N], B = new double[N, N], C = new double[N, N];
// Mutex mutex = new Mutex();
// for(int i=0; i<N; i++) for(int j=0; j<N; j++) { A[i,j] = 1; B[i,j] = 2; }
//
// Parallel.For(0, 4, p => {
//     int start = p * 25, end = (p + 1) * 25;
//     for (int i = start; i < end; i++)
//     for (int j = 0; j < N; j++) {
//         double sum = 0;
//         for (int k = 0; k < N; k++) sum += A[i, k] * B[k, j];
//         mutex.WaitOne();
//         C[i, j] = sum;
//         mutex.ReleaseMutex();
//     }
// });
// Console.WriteLine($"Перша: {C[0,0]}, Остання: {C[99,99]}, Сума: {C.Cast<double>().Sum()}");
//
//
// //                                                     2
//
//
// int[] nums = Enumerable.Range(1, 200_000).ToArray();
// List<int> result4 = new List<int>();
// Mutex m4 = new Mutex();
//
// Parallel.For(0, 5, p => {
//     var sub = nums.Skip(p * 40_000).Take(40_000).Where(n => n % 7 == 0);
//     m4.WaitOne();
//     result4.AddRange(sub);
//     m4.ReleaseMutex();
// });
// Console.WriteLine($"К-сть: {result4.Count}, Сума: {result4.LongCount()}, Сер: {result4.Average()}");
//
//
// //                                                         3
//
// long[] freq = new long[26];
// Mutex[] m5 = Enumerable.Range(0, 26).Select(_ => new Mutex()).ToArray();
//
// Parallel.For(0, 6, i => {
//     string text = File.ReadAllText($"file{i}.txt").ToLower();
//     foreach (char c in text) {
//         if (c >= 'a' && c <= 'z') {
//             int idx = c - 'a';
//             m5[idx].WaitOne();
//             freq[idx]++;
//             m5[idx].ReleaseMutex();
//         }
//     }
// });
// //                                                          4
//
// var images = Enumerable.Range(1, 12).Select(i => $"Img_{i}.jpg").ToList();
// SemaphoreSlim sem = new SemaphoreSlim(1, 1);
// int stage1 = 0, stage2 = 0, stage3 = 0;
//
// foreach(var img in images) {
//     Task.Run(() => {
//         Interlocked.Increment(ref stage1);
//         Thread.Sleep(100);
//         Interlocked.Increment(ref stage2);
//         sem.Wait(); 
//         Interlocked.Increment(ref stage3);
//         sem.Release();
//     });
// }
//
// //                                                             5
//
// SemaphoreSlim dbSem = new SemaphoreSlim(4, 4);
// double[] waitTimes = new double[10];
// int queued = 0;
//
// Parallel.For(0, 10, i => {
//     var sw = Stopwatch.StartNew();
//     if (dbSem.CurrentCount == 0) Interlocked.Increment(ref queued);
//     dbSem.Wait();
//     waitTimes[i] = sw.Elapsed.TotalMilliseconds;
//     Thread.Sleep(200);
//     dbSem.Release();
// });
// Console.WriteLine($"Сер. очікування: {waitTimes.Average()}мс, Чекали: {queued}");
//
// //                                                           6
//
// SemaphoreSlim gpu = new SemaphoreSlim(4, 4);
// var scenes = Enumerable.Range(1, 15).Select(i => new { ID = i, Diff = new Random().Next(1, 6) });
//
// Parallel.ForEach(scenes, s => {
//     gpu.Wait();
//     Console.WriteLine($"Сцена {s.ID} рендериться...");
//     Thread.Sleep(s.Diff * 100);
//     gpu.Release();
// });
//
// //                                                               7
//
//
// SemaphoreSlim printer = new SemaphoreSlim(1, 1);
// var docs = new[] { (N: "D1", P: "high"), (N: "D2", P: "low") };
//
// var highPriority = docs.Where(d => d.P == "high");
// var lowPriority = docs.Where(d => d.P == "low");
//
// foreach(var d in highPriority.Concat(lowPriority)) {
//     printer.Wait();
//     Console.WriteLine($"Друкується {d.N}");
//     Thread.Sleep(100);
//     printer.Release();
// }
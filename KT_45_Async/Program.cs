using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace KT_45_Async
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            DataLoader loader = new DataLoader();

            Stopwatch sw = Stopwatch.StartNew();
            string user1 = await loader.LoadUserAsync(1);
            string settings1 = await loader.LoadSettingsAsync();
            sw.Stop();
            Console.WriteLine($"Последовательно: {user1}, {settings1} | Время: {sw.ElapsedMilliseconds} мс");

            sw.Restart();
            Task<string> userTask = loader.LoadUserAsync(2);
            Task<string> settingsTask = loader.LoadSettingsAsync();
            await Task.WhenAll(userTask, settingsTask);
            sw.Stop();
            Console.WriteLine($"Параллельно: {userTask.Result}, {settingsTask.Result} | Время: {sw.ElapsedMilliseconds} мс");

            sw.Restart();
            string cachedUser = await loader.GetCachedAsync(1);
            sw.Stop();
            Console.WriteLine($"Из кэша: {cachedUser} | Время: {sw.ElapsedMilliseconds} мс");
        }
    }
}

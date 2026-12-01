using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KT_45_Async
{
    public class DataLoader
    {
        private readonly Dictionary<int, string> _cache = new Dictionary<int, string>();

        public async Task<string> LoadUserAsync(int id)
        {
            await Task.Delay(300);
            string user = $"User #{id}";
            _cache[id] = user;
            return user;
        }

        public async Task<string> LoadSettingsAsync()
        {
            await Task.Delay(200);
            return "Settings loaded";
        }

        public async ValueTask<string> GetCachedAsync(int id)
        {
            if (_cache.TryGetValue(id, out string? cached))
            {
                return cached;
            }

            return await LoadUserAsync(id);
        }
    }
}
# KT_45_Async

# Вариант 1. Имитация загрузки данных
1. Async-метод Task<string> LoadUserAsync(int id) — имитирует загрузку пользователя через Task.Delay(300) и возвращает строку.
2. Async-метод Task<string> LoadSettingsAsync() — аналогично, Task.Delay(200).
3. Последовательный вызов обоих методов через await, вывод времени через Stopwatch.
4. Параллельный вызов обоих через Task.WhenAll, вывод времени — покажите, что параллельный вариант быстрее.
5. ValueTask<string> GetCachedAsync(int id) — возвращает кэшированный результат без Task.Delay, если id уже загружался (Dictionary как кэш); покажите, что при попадании в кэш задержки нет.

# Ограничения
Метод Main должен быть объявлен как async Task Main(...) — запуск async-методов через .Result или .Wait() не засчитывается, так как это блокирующий вызов и он нивелирует смысл асинхронности.

# Результаты и проверочные ключи
<img width="1708" height="282" alt="изображение" src="https://github.com/user-attachments/assets/98e942a2-38f5-42a2-b437-6d70dd95a735" />

# Мои результаты: 
<img width="666" height="120" alt="изображение" src="https://github.com/user-attachments/assets/9430f651-44c2-45d7-b6d4-41c29c0a538d" />

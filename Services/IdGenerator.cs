using System;
using System.IO;
using System.Linq;

namespace Services;

/// <summary>
/// Генератор ID для сутностей, читає максимальний ID з CSV файлу
/// </summary>
public class IdGenerator
{
    private string FilePath;

    public IdGenerator(string filePath)
    {
        FilePath = filePath;
    }

    /// <summary>
    /// Генерує наступний ID на основі максимального ID у файлі
    /// Працює навіть при пошкоджених рядках
    /// </summary>
    /// <returns>Наступний ID</returns>
    public int GetNextId()
    {
        try
        {
            // Якщо файл не існує, повертаємо 1
            if (!File.Exists(FilePath))
                return 1;

            var lines = File.ReadAllLines(FilePath);
            
            // Якщо в файлі лише заголовок або файл пустий
            if (lines.Length <= 1)
                return 1;

            int maxId = 0;

            // Пропускаємо перший рядок (заголовок)
            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    string line = lines[i];
                    
                    // Пропускаємо порожні рядки
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Розділяємо рядок на частини
                    var parts = line.Split(',');
                    
                    // Пропускаємо рядки з неправильною кількістю полів
                    if (parts.Length < 1)
                        continue;

                    // Намагаємося отримати ID з першого поля
                    if (int.TryParse(parts[0].Trim(), out int id))
                    {
                        if (id > maxId)
                            maxId = id;
                    }
                }
                catch
                {
                    // Пропускаємо пошкоджені рядки - продовжуємо роботу
                    continue;
                }
            }

            return maxId + 1;
        }
        catch
        {
            // У разі будь-якої помилки повертаємо 1
            return 1;
        }
    }

    /// <summary>
    /// Повертає максимальний ID, що є у файлі
    /// </summary>
    /// <returns>Максимальний ID або 0, якщо файл пустий</returns>
    public int GetMaxId()
    {
        try
        {
            if (!File.Exists(FilePath))
                return 0;

            var lines = File.ReadAllLines(FilePath);
            
            if (lines.Length <= 1)
                return 0;

            int maxId = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    string line = lines[i];
                    
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split(',');
                    
                    if (parts.Length < 1)
                        continue;

                    if (int.TryParse(parts[0].Trim(), out int id))
                    {
                        if (id > maxId)
                            maxId = id;
                    }
                }
                catch
                {
                    continue;
                }
            }

            return maxId;
        }
        catch
        {
            return 0;
        }
    }
}

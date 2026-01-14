using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Services;

public class CsvService<T> where T : new()
{
    private string FilePath;
    private IdGenerator idGenerator;

    public CsvService(string filePath)
    {
        FilePath = filePath;
        idGenerator = new IdGenerator(filePath);
        
        if (!Directory.Exists(Path.GetDirectoryName(FilePath)))
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        if (!File.Exists(FilePath))
            File.WriteAllText(FilePath, GenerateHeader());
    }

    private string GenerateHeader()
    {
        var props = typeof(T).GetProperties();
        return string.Join(",", props.Select(p => p.Name));
    }

    public List<T> GetAll()
    {
        List<T> list = new List<T>();
        try
        {
            var lines = File.ReadAllLines(FilePath);
            if (lines.Length <= 1) return list;

            var headers = lines[0].Split(',');

            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) 
                        continue;
                    
                    var values = lines[i].Split(',');
                    var obj = new T();
                    
                    for (int j = 0; j < headers.Length && j < values.Length; j++)
                    {
                        var prop = typeof(T).GetProperty(headers[j].Trim());
                        if (prop == null) continue;
                        
                        try
                        {
                            if (prop.PropertyType == typeof(int))
                                prop.SetValue(obj, int.TryParse(values[j].Trim(), out int val) ? val : 0);
                            else
                                prop.SetValue(obj, values[j].Trim());
                        }
                        catch
                        {
                            // Пропускаємо некоректні значення
                            continue;
                        }
                    }
                    list.Add(obj);
                }
                catch
                {
                    // Пропускаємо пошкоджені рядки
                    continue;
                }
            }
        }
        catch
        {
            return new List<T>();
        }
        return list;
    }

    public void Add(T item)
    {
        try
        {
            var props = typeof(T).GetProperties();
            int nextId = idGenerator.GetNextId();
            
            var idProp = typeof(T).GetProperty("Id");
            if (idProp != null)
                idProp.SetValue(item, nextId);

            var values = props.Select(p => p.GetValue(item)?.ToString() ?? "");
            File.AppendAllText(FilePath, string.Join(",", values) + Environment.NewLine);
        }
        catch
        {
            // Помилка при додаванні
            throw;
        }
    }
}

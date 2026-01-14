using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Models;

namespace Services;

public class AuthService
{
    private string FilePath;
    private IdGenerator idGenerator;

    public AuthService(string filePath)
    {
        FilePath = filePath;
        idGenerator = new IdGenerator(filePath);
        
        if (!Directory.Exists(Path.GetDirectoryName(FilePath)))
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        if (!File.Exists(FilePath))
            File.WriteAllText(FilePath, "Id,Email,PasswordHash\n");
    }

    private List<User> GetAll()
    {
        List<User> users = new List<User>();
        try
        {
            var lines = File.ReadAllLines(FilePath);
            if (lines.Length <= 1) return users;
            
            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) 
                        continue;
                    
                    var parts = lines[i].Split(',');
                    if (parts.Length < 3) 
                        continue;

                    if (int.TryParse(parts[0].Trim(), out int id))
                    {
                        users.Add(new User
                        {
                            Id = id,
                            Email = parts[1].Trim(),
                            PasswordHash = parts[2].Trim()
                        });
                    }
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
            // Повертаємо пустий список у разі помилки
            return new List<User>();
        }
        return users;
    }

    private string Hash(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    public bool Register(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return false;

        var users = GetAll();
        if (users.Any(u => u.Email == email)) 
            return false;

        int nextId = idGenerator.GetNextId();
        var hash = Hash(password);
        
        try
        {
            File.AppendAllText(FilePath, $"{nextId},{email},{hash}\n");
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return false;

        var hash = Hash(password);
        var users = GetAll();
        return users.Any(u => u.Email == email && u.PasswordHash == hash);
    }

    public bool UserExists(string email)
    {
        return GetAll().Any(u => u.Email == email);
    }
}

using System;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Todo.Models;

namespace Todo.Services
{
    public class SessionManagerService : ISessionManagerService
    {
        public void Add(string key, object obj, HttpContext context)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            string json = JsonSerializer.Serialize(obj);
            context.Session.SetString(key, json);
        }

        public T Get<T>(string key, HttpContext context)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key cannot be null or empty", nameof(key));

            string json = context.Session.GetString(key);

            if (string.IsNullOrEmpty(json))
                return default; 

            return JsonSerializer.Deserialize<T>(json);
        }
    }
}

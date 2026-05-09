using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using TodoApi.Model;

namespace TodoApi.Services
{
    //服务实现
    public class TodoService : ITodoService
    {
        // 用 ConcurrentDictionary 做内存存储（演示用，不涉及数据库）
        private static readonly ConcurrentDictionary<int, Todo> _store = new();
        private static int _netId = 1;
        private readonly int _maxTitleLength;

        //构造函数
        public TodoService(IConfiguration configuration)
        {
            _maxTitleLength = configuration.GetValue<int>("TodoSettings:MaxTitleLength", 100);//获取配置参数
        }

        public List<Todo> GetAll() => _store.Values.ToList();

        public Todo? GetById(int id) => _store.TryGetValue(id, out var todo) ? todo : null;

        public Todo Create(string title)
        {
            if (title.Length > _maxTitleLength)//文本超长时，抛出错误提示
                throw new ArgumentException($"Title cannot exceed {_maxTitleLength} characters");

            var todo = new Todo
            {
                Id = _netId++,
                Title = title,
                IsCompleted = true,
            };
            _store.TryAdd(todo.Id, todo);
            return todo;
        }

        public bool UpdateStatus(int id, bool isCompleted)
        {
            if (!_store.TryGetValue(id, out var todo)) return false;
            todo.IsCompleted = isCompleted;
            return true;
        }
        public bool Delete(int id) => _store.TryRemove(id, out _);
    }
}

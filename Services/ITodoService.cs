using System;
using System.Collections.Generic;
using System.Text;
using TodoApi.Model;

namespace TodoApi.Services
{
    //服务接口
    public interface ITodoService
    {
        List<Todo> GetAll();
        Todo? GetById(int id);
        Todo Create(string title);
        bool UpdateStatus(int id, bool isCompleted);
        bool Delete(int id);
    }
}

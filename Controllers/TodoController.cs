using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Model;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // 路由: /api/todo
    public class TodoController: ControllerBase
    {
        private readonly ITodoService _todoService;

        // 构造函数注入 —— 这是 .NET Core 依赖注入的标准写法
        public TodoController (ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_todoService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todo = _todoService.GetById(id);
            if (todo == null) return NotFound();
            return Ok(todo);
        }

        [HttpPost]
        public IActionResult Create([FromBody] string title)
        {
            if (string.IsNullOrEmpty(title))
                return BadRequest("Title cannot be empty");
            var todo = _todoService.Create(title);
            return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
        }

        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody]bool isCompleted )
        {
            var result = _todoService.UpdateStatus(id, isCompleted);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _todoService.Delete(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}

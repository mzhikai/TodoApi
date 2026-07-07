using System;
using System.Collections.Generic;
using System.Text;
using TodoApi.Model;

namespace TodoApi.Services
{
    /// <summary>
    /// 服务接口：定义对 <see cref="Todo"/> 实体的常用操作契约。
    /// 实现该接口的类负责数据的创建、读取、更新和删除（CRUD）等行为。
    /// </summary>
    public interface ITodoService
    {
        /// <summary>
        /// 获取所有的 Todo 条目。
        /// </summary>
        /// <returns>包含所有 <see cref="Todo"/> 对象的列表。</returns>
        List<Todo> GetAll();

        /// <summary>
        /// 根据指定的标识符获取单个 Todo。
        /// </summary>
        /// <param name="id">要查找的 Todo 的唯一标识。</param>
        /// <returns>找到时返回对应的 <see cref="Todo"/>，否则返回 <c>null</c>。</returns>
        Todo? GetById(int id);

        /// <summary>
        /// 根据指定标题创建一个新的 Todo。
        /// </summary>
        /// <param name="title">新 Todo 的标题。</param>
        /// <returns>创建成功后返回包含新数据（如分配的 Id 和默认状态）的 <see cref="Todo"/> 对象。</returns>
        Todo Create(string title);

        /// <summary>
        /// 更新指定 Todo 的完成状态。
        /// </summary>
        /// <param name="id">要更新的 Todo 的唯一标识。</param>
        /// <param name="isCompleted">新的完成状态（true 表示已完成）。</param>
        /// <returns>如果更新成功返回 <c>true</c>，否则返回 <c>false</c>（例如未找到该项）。</returns>
        bool UpdateStatus(int id, bool isCompleted);

        /// <summary>
        /// 删除指定 Id 的 Todo 条目。
        /// </summary>
        /// <param name="id">要删除的 Todo 的唯一标识。</param>
        /// <returns>删除成功返回 <c>true</c>，否则返回 <c>false</c>（例如未找到）。</returns>
        bool Delete(int id);
    }
}
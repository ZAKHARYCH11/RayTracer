using System;
using System.Collections.Generic;
using System.Text;
using OpenTK.Graphics.OpenGL4;
using RayTracer.Views;

namespace RayTracer.Views
{
    /// <summary>
    /// Типы данных атрибутов
    /// </summary>
    public enum AttribType
    {
        Float = VertexAttribPointerType.Float
    }

    /// <summary>
    /// Типы данных элементов
    /// </summary>
    public enum ElementType
    {
        UnsignedInt = DrawElementsType.UnsignedInt
    }

    /// <summary>
    /// Массив объектов (VAO)
    /// </summary>
    public class ArrayObject : IDisposable
    {
        private const int ErrorCode = -1;

        public int ArrayID { private set; get; } = 0;

        private bool _active = false;

        private List<int> _attribsList;
        private List<BufferObject> _buffersList;

        public ArrayObject()
        {
            _attribsList = new List<int>();
            _buffersList = new List<BufferObject>();
            ArrayID = GL.GenVertexArray();
        }

        /// <summary>
        /// Активация массива
        /// </summary>
        public void Activate()
        {
            _active = true;
            GL.BindVertexArray(ArrayID);
        }

        /// <summary>
        /// Деактивация массива
        /// </summary>
        public void Deactivate()
        {
            _active = false;
            GL.BindVertexArray(0);
        }

        /// <summary>
        /// Активен ли массив
        /// </summary>
        /// <returns>true, если активен</returns>
        public bool IsActive()
        {
            return _active;
        }

        /// <summary>
        /// Привязка буффера к массиву
        /// </summary>
        /// <param name="buffer">Привязываемый буффер</param>
        public void AttachBuffer(BufferObject buffer)
        {
            if (IsActive() != true)
                Activate();

            buffer.Activate();
            _buffersList.Add(buffer);
        }

        /// <summary>
        /// Передача данных о вершинах в вершинный шейдер
        /// </summary>
        /// <param name="index">Индекс атрибута</param>
        /// <param name="elementsPerVertex">Количество атрибутов у вершины</param>
        /// <param name="type">Тип данных элемента</param>
        /// <param name="stride">Шаг</param>
        /// <param name="offset">Смещение</param>
        public void AttribPointer(int index, int elementsPerVertex, AttribType type, int stride, int offset)
        {
            _attribsList.Add(index);
            GL.EnableVertexAttribArray(index);
            GL.VertexAttribPointer(index, elementsPerVertex, (VertexAttribPointerType)type, false, stride, offset);
        }

        public void Draw(int start, int count)
        {
            Activate();
            GL.DrawArrays(PrimitiveType.Triangles, start, count);
        }

        /// <summary>
        /// Отрисовка элементов массива
        /// </summary>
        /// <param name="start">Смещение</param>
        /// <param name="count">Количество элементов</param>
        /// <param name="type">Тип данных элемента</param>
        public void DrawElements(int start, int count, ElementType type)
        {
            Activate();
            GL.DrawElements(PrimitiveType.Triangles, count, (DrawElementsType)type, start);
        }

        public void DisableAttribAll()
        {
            foreach (int attrib in _attribsList)
                GL.DisableVertexAttribArray(attrib);
        }

        /// <summary>
        /// Удаление массива
        /// </summary>
        public void Delete()
        {
            if (ArrayID == ErrorCode)
                return;

            Deactivate();
            GL.DeleteVertexArray(ArrayID);

            foreach (BufferObject buffer in _buffersList)
                buffer.Dispose();

            ArrayID = ErrorCode;
        }

        public void Dispose()
        {
            Delete();
            GC.SuppressFinalize(this);
        }
    }
}

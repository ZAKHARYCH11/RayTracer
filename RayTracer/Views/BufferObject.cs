using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using OpenTK.Graphics.OpenGL4;

namespace RayTracer.Views
{
    /// <summary>
    /// Типы буффера
    /// </summary>
    public enum BufferType
    {
        ArrayBuffer = BufferTarget.ArrayBuffer,
        ElementBuffer = BufferTarget.ElementArrayBuffer
    }

    /// <summary>
    /// Типы отрисовки
    /// </summary>
    public enum BufferHint
    {
        StaticDraw = BufferUsageHint.StaticDraw
    }

    /// <summary>
    /// Буффер объектов (VBO)
    /// </summary>
    public sealed class BufferObject : IDisposable
    {
        private const int ErrorCode = -1;

        public int BufferID { private set; get; } = 0;
        private readonly BufferTarget _type;
        private bool _active = false;

        public BufferObject(BufferType type)
        {
            _type = (BufferTarget)type;
            BufferID = GL.GenBuffer();
        }

        /// <summary>
        /// Запись данных в буффер
        /// </summary>
        /// <typeparam name="T">Тип данных</typeparam>
        /// <param name="data">Массив данных</param>
        /// <param name="hint">Тип отрисовки</param>
        public void SetData<T>(T[] data, BufferHint hint) where T : struct
        {
            if (data.Length == 0)
                throw new ArgumentException("Массив должен содержать хотябы один элемент", "data");

            Activate();
            GL.BufferData(_type, (IntPtr)(data.Length * Marshal.SizeOf(typeof(T))), data, (BufferUsageHint)hint);
        }

        /// <summary>
        /// Активация буффера
        /// </summary>
        public void Activate()
        {
            _active = true;
            GL.BindBuffer(_type, BufferID);
        }

        /// <summary>
        /// Деактивация буффера
        /// </summary>
        public void Deactivate()
        {
            _active = false;
            GL.BindBuffer(_type, 0);
        }

        /// <summary>
        /// Ативен ли буффер
        /// </summary>
        /// <returns>true, если активен</returns>
        public bool IsActive()
        {
            return _active;
        }

        /// <summary>
        /// Удаление буффера
        /// </summary>
        public void Delete()
        {
            if (BufferID == ErrorCode)
                return;

            Deactivate();
            GL.DeleteBuffer(BufferID);

            BufferID = ErrorCode;
        }

        public void Dispose()
        {
            Delete();
            GC.SuppressFinalize(this);
        }
    }
}
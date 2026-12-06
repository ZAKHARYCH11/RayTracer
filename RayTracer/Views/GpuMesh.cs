using System;

namespace RayTracer.Views
{
    /// <summary>
    /// Геометрия в видеопамяти: VAO + VBO + EBO
    /// </summary>
    public sealed class GpuMesh : IDisposable
    {
        private readonly ArrayObject _vao;
        private readonly int _indexCount;

        public GpuMesh(float[] vertices, uint[] indices)
        {
            _indexCount = indices.Length;

            _vao = new ArrayObject();
            _vao.Activate();

            var ebo = new BufferObject(BufferType.ElementBuffer);
            _vao.AttachBuffer(ebo);
            ebo.SetData(indices, BufferHint.StaticDraw);

            var vbo = new BufferObject(BufferType.ArrayBuffer);
            _vao.AttachBuffer(vbo);
            vbo.SetData(vertices, BufferHint.StaticDraw);

            int stride = 5 * sizeof(float);
            _vao.AttribPointer(0, 3, AttribType.Float, stride, 0);
            _vao.AttribPointer(1, 2, AttribType.Float, stride, 3 * sizeof(float));

            _vao.Deactivate();
        }

        public void Draw()
        {
            _vao.DrawElements(0, _indexCount, ElementType.UnsignedInt);
            _vao.Deactivate();
        }

        public void Dispose() => _vao.Dispose();
    }
}
using OpenTK.Mathematics;
using System;
using System.Collections.Generic;

namespace RayTracer.Views
{
    /// <summary>
    /// Создание 3д моделей объектов
    /// </summary>
    public static class MeshFactory
    {
        /// <summary>
        /// Создание сферы
        /// </summary>
        /// <param name="rings">Количество колец</param>
        /// <param name="sectors">Количество секторов</param>
        /// <returns>Mesh сферы</returns>
        public static GpuMesh CreateUnitSphere(int rings = 20, int sectors = 20)
        {
            var vertices = new List<float>((rings + 1) * (sectors + 1) * 5);
            var indices = new List<uint>(rings * sectors * 6);

            for (int i = 0; i <= rings; i++)
            {
                float theta = MathF.PI * i / rings;
                for (int j = 0; j <= sectors; j++)
                {
                    float phi = 2f * MathF.PI * j / sectors;

                    vertices.Add(MathF.Sin(theta) * MathF.Cos(phi));   // x
                    vertices.Add(MathF.Cos(theta));                    // y
                    vertices.Add(MathF.Sin(theta) * MathF.Sin(phi));   // z
                    vertices.Add((float)j / sectors);                  // u
                    vertices.Add((float)i / rings);                    // v
                }
            }

            uint row = (uint)(sectors + 1);
            for (int i = 0; i < rings; i++)
            {
                for (int j = 0; j < sectors; j++)
                {
                    uint a = (uint)i * row + (uint)j;   // (i,   j)
                    uint b = a + row;                   // (i+1, j)
                    uint c = a + 1;                     // (i,   j+1)
                    uint d = b + 1;                     // (i+1, j+1)

                    indices.AddRange(new uint[] { a, c, b, c, d, b });
                }
            }

            return new GpuMesh(vertices.ToArray(), indices.ToArray());
        }

        /// <summary>
        /// Создание куба
        /// </summary>
        /// <returns>Mesh куба</returns>
        public static GpuMesh CreateUnitCube()
        {
            int vertCount = 24;
            int indexCount = 36;
            float half = 1.0f / 2.0f;
            var vertices = new List<float>(vertCount * 5);
            var indices = new List<uint>(indexCount * 6);

            void AddVert(float x, float y, float z, int col, int row, float u, float v)
            {
                float pad = 0.01f;
                float localU = (col + u * (1.0f - 2 * pad) + pad) / 3.0f;
                float localV = (row + v * (1.0f - 2 * pad) + pad) / 2.0f;

                vertices.Add(x);
                vertices.Add(y);
                vertices.Add(z);
                vertices.Add(localU);
                vertices.Add(localV);
            }

            // Передняя грань
            AddVert(-half, -half, half, 0, 0, 0, 1);
            AddVert(half, -half, half, 0, 0, 1, 1);
            AddVert(half, half, half, 0, 0, 1, 0);
            AddVert(-half, half, half, 0, 0, 0, 0);

            // Задняя грань
            AddVert(half, -half, -half, 1, 0, 0, 1);
            AddVert(-half, -half, -half, 1, 0, 1, 1);
            AddVert(-half, half, -half, 1, 0, 1, 0);
            AddVert(half, half, -half, 1, 0, 0, 0);

            // Верхняя грань
            AddVert(-half, half, half, 2, 0, 0, 1);
            AddVert(half, half, half, 2, 0, 1, 1);
            AddVert(half, half, -half, 2, 0, 1, 0);
            AddVert(-half, half, -half, 2, 0, 0, 0);

            // Нижняя грань
            AddVert(-half, -half, -half, 0, 1, 0, 1);
            AddVert(half, -half, -half, 0, 1, 1, 1);
            AddVert(half, -half, half, 0, 1, 1, 0);
            AddVert(-half, -half, half, 0, 1, 0, 0);

            // Правая грань
            AddVert(half, -half, half, 1, 1, 0, 1);
            AddVert(half, -half, -half, 1, 1, 1, 1);
            AddVert(half, half, -half, 1, 1, 1, 0);
            AddVert(half, half, half, 1, 1, 0, 0);

            // Левая грань
            AddVert(-half, -half, -half, 2, 1, 0, 1);
            AddVert(-half, -half, half, 2, 1, 1, 1);
            AddVert(-half, half, half, 2, 1, 1, 0);
            AddVert(-half, half, -half, 2, 1, 0, 0);

            for (uint i = 0; i < vertCount; i += 4)
            {
                uint a = i;
                uint b = i + 1;
                uint c = i + 2;
                uint d = i + 3;

                indices.AddRange(new uint[] { a, b, c, a, c, d });
            }

            return new GpuMesh(vertices.ToArray(), indices.ToArray());
        }

        /// <summary>
        /// Создание цилиндра
        /// </summary>
        /// <param name="segments">Количество сегментов</param>
        /// <returns>Mesh цилиндра</returns>
        public static GpuMesh CreateUnitCylinder(int segments = 20)
        {
            float halfHeight = 0.5f;

            var vertices = new List<float>();
            var indices = new List<uint>();

            // Основания
            for(int k = 0; k < 2;  k++)
            {
                uint center = (uint)(vertices.Count / 5);
                float y = -halfHeight + k;
                float v0 = k == 0 ? 0.75f : 0.25f;

                AddVertex(vertices, 0f, y, 0f, 0.75f, v0);

                for (int i = 0; i < segments; i++)
                {
                    float theta = 2f * MathF.PI * (k == 0 ? i : segments - i) / segments;
                    float cos = MathF.Cos(theta), sin = MathF.Sin(theta);

                    AddVertex(vertices, cos, y, sin, 0.75f + 0.25f * cos, v0 + 0.25f * sin);
                }

                for (int i = 0; i < segments; i++)
                {
                    indices.Add(center);
                    indices.Add(center + 1 + (uint)i);
                    indices.Add(center + 1 + (uint)((i + 1) % segments));
                }
            }

            // Боковая поверхность
            uint sideStart = (uint)(vertices.Count / 5);
            for (int k = 0; k < 2; k++)
            {
                for (int i = 0; i <= segments; i++)
                {
                    float theta = 2f * MathF.PI * i / segments;
                    AddVertex(vertices, MathF.Cos(theta), -halfHeight + k, MathF.Sin(theta), 0.5f * i / segments, 1f - k);
                }
            }

            uint ring = (uint)(segments + 1);
            for (int i = 0; i < segments; i++)
            {
                uint a = sideStart + (uint)i;
                uint b = a + 1;
                uint c = a + ring;
                uint d = c + 1;

                indices.AddRange(new uint[] { a, c, b, b, c, d });
            }

            return new GpuMesh(vertices.ToArray(), indices.ToArray());
        }

        /// <summary>
        /// Создание конуса
        /// </summary>
        /// <param name="segments">Количество сегментов</param>
        /// <returns>Mesh конуса</returns>
        public static GpuMesh CreateUnitCone(int segments = 16)
        {
            var vertices = new List<float>((segments + 1) * 5);
            var indices = new List<uint>(segments * 3);

            AddVertex(vertices, 0f, 0f, 0f, 0f, 0f);
            for (int i = 0; i < segments; i++)
            {
                float theta = 2f * MathF.PI * i / segments;
                AddVertex(vertices, MathF.Cos(theta), MathF.Sin(theta), 1f, 0f, 0f);
            }

            for (int i = 0; i < segments; i++)
            {
                indices.Add(0);
                indices.Add((uint)(1 + i));
                indices.Add((uint)(1 + (i + 1) % segments));
            }

            return new GpuMesh(vertices.ToArray(), indices.ToArray());
        }

        /// <summary>
        /// Создание сетки
        /// </summary>
        /// <returns>Mesh сетки</returns>
        public static GpuMesh CreateGridQuad()
        {
            var vertices = new List<float>();
            AddVertex(vertices, -1f, 0f, -1f, 0f, 0f);
            AddVertex(vertices, 1f, 0f, -1f, 0f, 0f);
            AddVertex(vertices, 1f, 0f, 1f, 0f, 0f);
            AddVertex(vertices, -1f, 0f, 1f, 0f, 0f);

            return new GpuMesh(vertices.ToArray(), new uint[] { 0, 1, 2, 0, 2, 3 });
        }

        /// <summary>
        /// Добавляет в список значения
        /// </summary>
        private static void AddVertex(List<float> verts, float x, float y, float z, float u, float v)
        {
            verts.Add(x); verts.Add(y); verts.Add(z); verts.Add(u); verts.Add(v);
        }
    }
}
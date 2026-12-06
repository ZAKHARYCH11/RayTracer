using System;
using System.Collections.Generic;
using System.IO;
using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using RayTracer.Models;

namespace RayTracer.Views
{
    /// <summary>
    /// Класс, отвечающий за низкоуровневую 3D-отрисовку сцены средствами OpenGL
    /// </summary>
    public class OpenGLRenderer
    {
        private ShaderProgram? _meshShader, _skyShader, _gridShader;
        private readonly Dictionary<SceneObject, int> _textureCache = new Dictionary<SceneObject, int>();
        private readonly Dictionary<Type, GpuMesh> _meshes = new Dictionary<Type, GpuMesh>();
        private readonly Dictionary<Type, GpuMesh> _lightMeshes = new Dictionary<Type, GpuMesh>();
        private GpuMesh? _unitSphere, _gridQuad;
        private bool _gpuInitialized = false;
        private bool _pendingClearTextures = false;

        // public string GpuInfo { get; private set; } = "";

        /// <summary>
        /// Помечает кэш текстур видеокарты на безопасную очистку в следующем кадре
        /// </summary>
        public void ClearTextureCache()
        {
            _pendingClearTextures = true;
        }

        /// <summary>
        /// Выполняет полную отрисовку кадра сцены в текущий контекст OpenGL
        /// </summary>
        /// <param name="scene">Отрисовываемая сцена</param>
        /// <param name="viewportWidth">Ширина области просмотра</param>
        /// <param name="viewportHeight">Высота области просмотра</param>
        /// <param name="mode">Режим отображения</param>
        /// <param name="isGrid">true - отображение сетки</param>
        public void Render(Scene scene, double viewportWidth, double viewportHeight, ViewMode mode, bool isGrid)
        {
            // Инициализация ресурсов
            if (!_gpuInitialized)
            {
                InitializeGpuResources();
                _gpuInitialized = true;
            }

            // Очистка кэша текстур
            if (_pendingClearTextures)
            {
                foreach (var texId in _textureCache.Values)
                {
                    GL.DeleteTexture(texId);
                }
                _textureCache.Clear();
                _pendingClearTextures = false;
            }

            GL.DepthMask(true);
            GL.Disable(EnableCap.Blend);
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);

            // Цвет фона
            GL.ClearColor(0.15f, 0.15f, 0.15f, 1.0f);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            if (scene == null || scene.MainCamera == null) return;
            Camera cam = scene.MainCamera;

            // Настройка камеры
            float aspect = viewportHeight > 0 ? (float)(viewportWidth / viewportHeight) : 1.0f;
            if (aspect <= 0) aspect = 1.0f;

            float fovRad = MathHelper.DegreesToRadians(Math.Clamp(cam.FovDegrees, 1f, 179.99f));
            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(fovRad, aspect, 0.1f, 100f);
            Matrix4 view = Matrix4.LookAt(cam.Position, cam.Position + cam.Direction, cam.Up);
            Matrix4 viewProj = view * projection;

            DrawSky(scene.Skybox, view, projection);
            DrawObjects(scene, viewProj, mode);

            if (mode != ViewMode.Lightmap)
            {
                if (isGrid) DrawGrid(cam.Position, viewProj);
                DrawLightGizmos(scene, viewProj);
            }
        }

        /// <summary>
        /// Инициализация ресурсов: шейдеры, модеои объектов
        /// </summary>
        private void InitializeGpuResources()
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "Assets", "shaders");
            _meshShader = new ShaderProgram(Path.Combine(dir, "mesh.vert"), Path.Combine(dir, "mesh.frag"));
            _skyShader = new ShaderProgram(Path.Combine(dir, "sky.vert"), Path.Combine(dir, "sky.frag"));
            _gridShader = new ShaderProgram(Path.Combine(dir, "grid.vert"), Path.Combine(dir, "grid.frag"));

            _unitSphere = MeshFactory.CreateUnitSphere();

            _meshes[typeof(Sphere)] = MeshFactory.CreateUnitSphere();
            _meshes[typeof(Cube)] = MeshFactory.CreateUnitCube();
            _meshes[typeof(Cylinder)] = MeshFactory.CreateUnitCylinder();

            _lightMeshes[typeof(PointLight)] = MeshFactory.CreateUnitSphere(8, 8);
            _lightMeshes[typeof(SpotLight)] = MeshFactory.CreateUnitCone();

            _gridQuad = MeshFactory.CreateGridQuad();

            // GpuInfo = GL.GetString(StringName.Renderer) + " | OpenGL " + GL.GetString(StringName.Version);
        }

        /// <summary>
        /// Отрисовка неба
        /// </summary>
        /// <param name="sky">Объект неба</param>
        /// <param name="view">Матрица представления</param>
        /// <param name="projection">Матрица проекции</param>
        private void DrawSky(Skybox? sky, Matrix4 view, Matrix4 projection)
        {
            if (sky == null) return;

            GL.Disable(EnableCap.DepthTest);
            GL.Disable(EnableCap.CullFace);
            GL.DepthMask(false);

            Matrix4 viewNoTranslation = new Matrix4(new Matrix3(view));

            _skyShader!.ActiveProgram();
            _skyShader.SetMatrix4("uViewProj", viewNoTranslation * projection);
            _skyShader.SetUniform3("uColorTop", sky.ColorTop);
            _skyShader.SetUniform3("uColorBottom", sky.ColorBottom);
            _unitSphere!.Draw();
            _skyShader.DeactiveProgram();

            GL.DepthMask(true);
            GL.Enable(EnableCap.DepthTest);
        }

        /// <summary>
        /// Отрисовка объектов сцены
        /// </summary>
        /// <param name="scene">Сцена</param>
        /// <param name="viewProj">Проекция представления</param>
        /// <param name="mode">Режим отображения</param>
        private void DrawObjects(Scene scene, Matrix4 viewProj, ViewMode mode)
        {
            GL.Enable(EnableCap.DepthTest);

            if (mode == ViewMode.Wireframe)
            {
                GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Line);
                GL.Disable(EnableCap.CullFace);
            }
            else
            {
                GL.Enable(EnableCap.CullFace);
                GL.CullFace(CullFaceMode.Back);
            }

            _meshShader!.ActiveProgram();
            _meshShader.SetMatrix4("uViewProj", viewProj);
            _meshShader.SetInt("uLightmap", 0);

            foreach (var obj in scene.Objects)
            {
                if (!_meshes.TryGetValue(obj.GetType(), out var mesh)) continue;

                bool useLightmap = mode == ViewMode.Lightmap && obj.Lightmap != null;
                if (useLightmap)
                {
                    GL.ActiveTexture(TextureUnit.Texture0);
                    GL.BindTexture(TextureTarget.Texture2D, GetOrLoadTexture(obj));
                }

                Vector3 c = obj.Material.Color;
                _meshShader.SetMatrix4("uModel", obj.GetModelMatrix());
                _meshShader.SetUniform4("uColor", new Vector4(c, 1f));
                _meshShader.SetInt("uUseTexture", useLightmap ? 1 : 0);
                mesh.Draw();
            }

            _meshShader.DeactiveProgram();
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);
        }

        /// <summary>
        /// Отрисовка сетки
        /// </summary>
        /// <param name="cameraPos">Позиция камеры</param>
        /// <param name="viewProj">Проекция представления</param>
        private void DrawGrid(Vector3 cameraPos, Matrix4 viewProj)
        {
            float extent = MathF.Min(90f, 30f + MathF.Abs(cameraPos.Y) * 10f);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthMask(false);
            GL.Disable(EnableCap.CullFace);
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            GL.Enable(EnableCap.PolygonOffsetFill);
            GL.PolygonOffset(-1f, -1f);

            _gridShader!.ActiveProgram();
            _gridShader.SetMatrix4("uViewProj", viewProj);
            _gridShader.SetUniform3("uCameraPos", cameraPos);
            _gridShader.SetFloat("uExtent", extent);
            _gridShader.SetUniform4("uColor", new Vector4(0.6f, 0.6f, 0.6f, 0.6f));
            _gridQuad!.Draw();
            _gridShader.DeactiveProgram();

            GL.Disable(EnableCap.PolygonOffsetFill);
            GL.Disable(EnableCap.Blend);
            GL.DepthMask(true);
        }

        /// <summary>
        /// Отрисовка источников света
        /// </summary>
        /// <param name="scene">Сцена</param>
        /// <param name="viewProj">Проекция представления</param>
        private void DrawLightGizmos(Scene scene, Matrix4 viewProj)
        {
            GL.Enable(EnableCap.DepthTest);
            GL.Disable(EnableCap.CullFace);
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Line);

            _meshShader!.ActiveProgram();
            _meshShader.SetMatrix4("uViewProj", viewProj);
            _meshShader.SetInt("uUseTexture", 0);

            foreach (var light in scene.Lights)
            {
                Matrix4? gizmo = light.GetGizmoMatrix();
                if (gizmo == null || !_lightMeshes.TryGetValue(light.GetType(), out var mesh)) continue;

                Vector3 c = light.Color;
                _meshShader.SetMatrix4("uModel", gizmo.Value);
                _meshShader.SetUniform4("uColor", new Vector4(c, 1f));
                mesh.Draw();
            }

            _meshShader.DeactiveProgram();
            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);
        }

        /// <summary>
        /// Загрузка световой карты в видеокарту
        /// </summary>
        /// <param name="obj">Объект сцены</param>
        /// <returns>ID текстуры OpenGL</returns>
        private int GetOrLoadTexture(SceneObject obj)
        {
            if (obj.Lightmap == null) return 0;

            if (_textureCache.ContainsKey(obj))
                return _textureCache[obj];

            int textureId = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, textureId);

            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            GL.PixelStore(PixelStoreParameter.UnpackAlignment, 1);

            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgb,
                          obj.Lightmap.Width, obj.Lightmap.Height, 0,
                          PixelFormat.Rgb, PixelType.UnsignedByte, obj.Lightmap.Pixels);

            _textureCache.Add(obj, textureId);
            return textureId;
        }


    }
}
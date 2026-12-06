using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace RayTracer.Views
{
    /// <summary>
    /// Класс для работы с шейдерами
    /// </summary>
    class ShaderProgram
    {
        private readonly Dictionary<string, int> _uniforms = new Dictionary<string, int>();

        private readonly int _vertexShader = 0;
        private readonly int _fragmentShader = 0;
        private readonly int _program = 0;

        public ShaderProgram(string vertexfile, string fragmentfile)
        {
            _vertexShader = CreateShader(ShaderType.VertexShader, vertexfile);
            _fragmentShader = CreateShader(ShaderType.FragmentShader, fragmentfile);

            _program = GL.CreateProgram();
            GL.AttachShader(_program, _vertexShader);
            GL.AttachShader(_program, _fragmentShader);

            GL.LinkProgram(_program);
            GL.GetProgram(_program, GetProgramParameterName.LinkStatus, out var code);
            if (code != (int)All.True)
            {
                var infoLog = GL.GetProgramInfoLog(_program);
                throw new Exception($"Ошибка линковки шейдерной программы № {_program} \n\n {infoLog}");
            }

            DeleteShader(_vertexShader);
            DeleteShader(_fragmentShader);
        }

        public void ActiveProgram() => GL.UseProgram(_program);
        public void DeactiveProgram() => GL.UseProgram(0);
        public void DeleteProgram() => GL.DeleteProgram(_program);

        public int GetAttribProgram(string name) => GL.GetAttribLocation(_program, name);

        public void SetFloat(string name, float value) => GL.Uniform1(GetUniformLoc(name), value);
        public void SetUniform3(string name, Vector3 v) => GL.Uniform3(GetUniformLoc(name), v);
        public void SetUniform4(string name, Vector4 v) => GL.Uniform4(GetUniformLoc(name), v);
        public void SetInt(string name, int value) => GL.Uniform1(GetUniformLoc(name), value);
        public void SetMatrix4(string name, Matrix4 m) => GL.UniformMatrix4(GetUniformLoc(name), false, ref m);

        /// <summary>
        /// Создание шейдера
        /// </summary>
        /// <param name="shaderType">Тип шейдера</param>
        /// <param name="shaderFile">Путь к шейдеру</param>
        /// <returns>Идентификатор шейдера</returns>
        private int CreateShader(ShaderType shaderType, string shaderFile)
        {
            string shaderStr = File.ReadAllText(shaderFile);
            int shaderID = GL.CreateShader(shaderType);
            GL.ShaderSource(shaderID, shaderStr);
            GL.CompileShader(shaderID);

            GL.GetShader(shaderID, ShaderParameter.CompileStatus, out var code);
            if (code != (int)All.True)
            {
                var infoLog = GL.GetShaderInfoLog(shaderID);
                throw new Exception($"Ошибка прикомпиляции шейдера № {shaderID} \n\n {infoLog}");
            }

            return shaderID;
        }

        /// <summary>
        /// Удаляет шейдер
        /// </summary>
        /// <param name="shader">Идентификатор шейдера</param>
        private void DeleteShader(int shader)
        {
            GL.DetachShader(_program, shader);
            GL.DeleteShader(shader);
        }

        /// <summary>
        /// Получает расположение юниформы в шейдере
        /// </summary>
        /// <param name="name">Имя юниформы</param>
        /// <returns>Расположение</returns>
        private int GetUniformLoc(string name)
        {
            if (!_uniforms.TryGetValue(name, out int loc))
            {
                loc = GL.GetUniformLocation(_program, name);
                _uniforms[name] = loc;
            }
            return loc;
        }
    }
}
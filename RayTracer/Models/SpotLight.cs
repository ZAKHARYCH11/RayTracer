using System;
using OpenTK.Mathematics;

namespace RayTracer.Models
{
    /// <summary>
    /// Направленный источник света
    /// </summary>
    public class SpotLight : Light
    {
        private Vector3 _position;
        private Vector3 _direction;
        private float _cutOffAngle;
        private float _range;

        /// <summary>
        /// Координаты источника
        /// </summary>
        public Vector3 Position
        {
            get { return _position; }
            set { _position = value; }
        }

        /// <summary>
        /// Направление света
        /// </summary>
        public Vector3 Direction
        {
            get { return _direction; }
            set { _direction = value.Normalized(); }
        }

        /// <summary>
        /// Угол освещения
        /// </summary>
        public float CutOffAngle
        {
            get { return _cutOffAngle; }
            set { _cutOffAngle = value; }
        }

        /// <summary>
        /// Дальность света
        /// </summary>
        public float Range
        {
            get { return _range; }
            set { _range = value; }
        }

        public SpotLight(string name, Vector3 color, float intensity, Vector3 position, Vector3 direction, float cutOffAngle, float range)
            : base(name, color, intensity)
        {
            _position = position;
            _direction = direction.Normalized();
            _cutOffAngle = cutOffAngle;
            _range = range;
        }

        public override Vector3 GetDirectionToLight(Vector3 point)
        {
            return (_position - point).Normalized();
        }
        public override float GetDistanceToLight(Vector3 point)
        {
            return (_position - point).Length;
        }

        public override float GetIntensityAt(Vector3 point)
        {
            float distance = (point - _position).Length;
            if (distance > _range)
                return 0f;

            float distanceRatio = distance / _range;
            float distAttenuation = Math.Max(0, 1.0f - distanceRatio * distanceRatio);

            Vector3 lightToPoint = (point - _position).Normalized();
            float cosTheta = Vector3.Dot(lightToPoint, Direction);
            float cosCutOff = (float)Math.Cos(MathHelper.DegreesToRadians(_cutOffAngle));

            if (cosTheta <= cosCutOff)
                return 0.0f;

            float spotAttenuation = (cosTheta - cosCutOff) / (1.0f - cosCutOff);

            spotAttenuation *= spotAttenuation;

            return Intensity * distAttenuation * spotAttenuation;
        }

        public override Matrix4? GetGizmoMatrix()
        {
            float angle = MathHelper.DegreesToRadians(Math.Clamp(_cutOffAngle, 1f, 89f));
            float length = _range;
            float radius = _range * MathF.Tan(angle);

            Vector3 helper = MathF.Abs(_direction.Y) > 0.99f ? Vector3.UnitX : Vector3.UnitY;
            Vector3 right = Vector3.Cross(helper, _direction).Normalized();
            Vector3 up = Vector3.Cross(_direction, right);

            return new Matrix4(
                new Vector4(right * radius, 0f),
                new Vector4(up * radius, 0f),
                new Vector4(_direction * length, 0f),
                new Vector4(_position, 1f));
        }

        public override Light Clone()
        {
            return new SpotLight(Name, Color, Intensity, _position, _direction, _cutOffAngle, _range);
        }
    }
}
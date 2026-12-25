using System;

namespace Vlbs.Server.Map
{
    public struct MapVector3
    {
        public float X;
        public float Y;
        public float Z;

        public MapVector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static MapVector3 Zero => new MapVector3(0f, 0f, 0f);

        public bool IsFinite => float.IsFinite(X) && float.IsFinite(Y) && float.IsFinite(Z);

        public bool IsZero => X == 0f && Y == 0f && Z == 0f;

        public float Length => MathF.Sqrt(X * X + Y * Y + Z * Z);

        public float DistanceTo(MapVector3 other)
        {
            float dx = X - other.X;
            float dy = Y - other.Y;
            float dz = Z - other.Z;
            return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        public static MapVector3 operator +(MapVector3 a, MapVector3 b)
        {
            return new MapVector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static MapVector3 operator -(MapVector3 a, MapVector3 b)
        {
            return new MapVector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static MapVector3 operator *(MapVector3 value, float scale)
        {
            return new MapVector3(value.X * scale, value.Y * scale, value.Z * scale);
        }

        public override string ToString()
        {
            return "(" + X + "; " + Y + "; " + Z + ")";
        }
    }

    public struct MapQuaternion
    {
        public float X;
        public float Y;
        public float Z;
        public float W;

        public MapQuaternion(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }

        public static MapQuaternion Identity => new MapQuaternion(0f, 0f, 0f, 1f);

        public bool IsFinite =>
            float.IsFinite(X) && float.IsFinite(Y) && float.IsFinite(Z) && float.IsFinite(W);

        public override string ToString()
        {
            return "(" + X + "; " + Y + "; " + Z + "; " + W + ")";
        }
    }

    public struct MapMatrix4x4
    {
        public float M00, M01, M02, M03;
        public float M10, M11, M12, M13;
        public float M20, M21, M22, M23;
        public float M30, M31, M32, M33;

        public static MapMatrix4x4 Identity
        {
            get
            {
                MapMatrix4x4 matrix = default;
                matrix.M00 = 1f;
                matrix.M11 = 1f;
                matrix.M22 = 1f;
                matrix.M33 = 1f;
                return matrix;
            }
        }

        public bool IsFinite
        {
            get
            {
                return float.IsFinite(M00) && float.IsFinite(M01) && float.IsFinite(M02) && float.IsFinite(M03)
                    && float.IsFinite(M10) && float.IsFinite(M11) && float.IsFinite(M12) && float.IsFinite(M13)
                    && float.IsFinite(M20) && float.IsFinite(M21) && float.IsFinite(M22) && float.IsFinite(M23)
                    && float.IsFinite(M30) && float.IsFinite(M31) && float.IsFinite(M32) && float.IsFinite(M33);
            }
        }

        public MapVector3 TransformPoint(MapVector3 local)
        {
            return new MapVector3(
                M00 * local.X + M01 * local.Y + M02 * local.Z + M03,
                M10 * local.X + M11 * local.Y + M12 * local.Z + M13,
                M20 * local.X + M21 * local.Y + M22 * local.Z + M23);
        }
    }
}

using System;
using System.Numerics;

namespace Vlbs.Server.Sim
{
    public struct CapsuleShape
    {
        public const int SphereSamples = 5;

        public float Radius;
        public float Height;
        public float CenterY;
        public float SkinWidth;
        public float StepOffset;
        public float SlopeLimit;

        public static CapsuleShape Default
        {
            get
            {
                CapsuleShape shape = default;
                shape.Radius = SimConstants.CapsuleRadius;
                shape.Height = SimConstants.CapsuleHeight;
                shape.CenterY = SimConstants.CapsuleCenterY;
                shape.SkinWidth = SimConstants.SkinWidth;
                shape.StepOffset = SimConstants.StepOffset;
                shape.SlopeLimit = SimConstants.SlopeLimit;
                return shape;
            }
        }

        public float CosSlopeLimit
        {
            get { return MathF.Cos(SlopeLimit * (MathF.PI / 180f)); }
        }

        /// <summary>Мировая позиция сферы капсулы (feetPosition — нижняя точка капсулы).</summary>
        public Vector3 SphereCenter(Vector3 feetPosition, int sample)
        {
            float bottom = Radius;
            float top = Height - Radius;
            float t = sample / (float)(SphereSamples - 1);
            return new Vector3(feetPosition.X, feetPosition.Y + bottom + (top - bottom) * t, feetPosition.Z);
        }

        public Vector3 BottomSphereCenter(Vector3 feetPosition)
        {
            return new Vector3(feetPosition.X, feetPosition.Y + Radius, feetPosition.Z);
        }
    }

    internal static class CapsuleMath
    {
        public static float Dot(Vector3 a, Vector3 b)
        {
            return a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }

        public static Vector3 Cross(Vector3 a, Vector3 b)
        {
            return new Vector3(
                a.Y * b.Z - a.Z * b.Y,
                a.Z * b.X - a.X * b.Z,
                a.X * b.Y - a.Y * b.X);
        }

        public static float HorizontalLength(Vector3 v)
        {
            return MathF.Sqrt(v.X * v.X + v.Z * v.Z);
        }

        public static Vector3 YawForward(float yawDegrees)
        {
            float radians = yawDegrees * (MathF.PI / 180f);
            return new Vector3(MathF.Sin(radians), 0f, MathF.Cos(radians));
        }

        public static Vector3 YawRight(float yawDegrees)
        {
            float radians = yawDegrees * (MathF.PI / 180f);
            return new Vector3(MathF.Cos(radians), 0f, -MathF.Sin(radians));
        }

        public static Vector3 CameraForward(float yawDegrees, float pitchDegrees)
        {
            float yaw = yawDegrees * (MathF.PI / 180f);
            float pitch = pitchDegrees * (MathF.PI / 180f);
            float horizontal = MathF.Cos(pitch);
            return new Vector3(
                MathF.Sin(yaw) * horizontal,
                MathF.Sin(pitch),
                MathF.Cos(yaw) * horizontal);
        }

        public static float DeltaAngle(float fromDegrees, float toDegrees)
        {
            float delta = (toDegrees - fromDegrees) % 360f;
            if (delta > 180f)
            {
                delta -= 360f;
            }
            else if (delta < -180f)
            {
                delta += 360f;
            }
            return delta;
        }

        public static float AngleDegrees(Vector3 a, Vector3 b)
        {
            float lenA = a.Length();
            float lenB = b.Length();
            if (lenA < 1e-6f || lenB < 1e-6f)
            {
                return 0f;
            }
            float cos = Dot(a, b) / (lenA * lenB);
            if (cos > 1f)
            {
                cos = 1f;
            }
            else if (cos < -1f)
            {
                cos = -1f;
            }
            return MathF.Acos(cos) * (180f / MathF.PI);
        }

        public static void ZeroTiny(ref Vector3 value, float threshold)
        {
            if (MathF.Abs(value.X) < threshold)
            {
                value.X = 0f;
            }
            if (MathF.Abs(value.Y) < threshold)
            {
                value.Y = 0f;
            }
            if (MathF.Abs(value.Z) < threshold)
            {
                value.Z = 0f;
            }
        }

        /// <summary>Сфера против OBB: нормаль от бокса к сфере и глубина проникновения.</summary>
        public static bool SphereVsBox(
            Vector3 center, float radius, Vector3 boxCenter, Vector3 halfExtents,
            Vector3 axisX, Vector3 axisY, Vector3 axisZ,
            out Vector3 normal, out float depth, out Vector3 point)
        {
            Vector3 d = center - boxCenter;
            float lx = Dot(d, axisX);
            float ly = Dot(d, axisY);
            float lz = Dot(d, axisZ);
            float px = MathF.Abs(lx) - halfExtents.X;
            float py = MathF.Abs(ly) - halfExtents.Y;
            float pz = MathF.Abs(lz) - halfExtents.Z;
            if (px <= 0f && py <= 0f && pz <= 0f)
            {
                return SphereInsideBox(center, radius, boxCenter, halfExtents, axisX, axisY, axisZ,
                    lx, ly, lz, px, py, pz, out normal, out depth, out point);
            }
            float cx = Clamp(lx, -halfExtents.X, halfExtents.X);
            float cy = Clamp(ly, -halfExtents.Y, halfExtents.Y);
            float cz = Clamp(lz, -halfExtents.Z, halfExtents.Z);
            point = boxCenter + axisX * cx + axisY * cy + axisZ * cz;
            Vector3 diff = center - point;
            float distSq = diff.LengthSquared();
            if (distSq >= radius * radius)
            {
                normal = Vector3.Zero;
                depth = 0f;
                return false;
            }
            float dist = MathF.Sqrt(distSq);
            if (dist < 1e-6f)
            {
                normal = Vector3.UnitY;
                depth = radius;
                return true;
            }
            normal = diff / dist;
            depth = radius - dist;
            return true;
        }

        private static bool SphereInsideBox(
            Vector3 center, float radius, Vector3 boxCenter, Vector3 halfExtents,
            Vector3 axisX, Vector3 axisY, Vector3 axisZ,
            float lx, float ly, float lz, float px, float py, float pz,
            out Vector3 normal, out float depth, out Vector3 point)
        {
            int axis = DeepestExitAxis(px, py, pz, out float best);
            Vector3 dir;
            float coord;
            float half;
            if (axis == 0)
            {
                dir = axisX;
                coord = lx;
                half = halfExtents.X;
            }
            else if (axis == 1)
            {
                dir = axisY;
                coord = ly;
                half = halfExtents.Y;
            }
            else
            {
                dir = axisZ;
                coord = lz;
                half = halfExtents.Z;
            }
            float sign = coord >= 0f ? 1f : -1f;
            normal = dir * sign;
            depth = radius - best;
            point = boxCenter + dir * (sign * half);
            return true;
        }

        private static int DeepestExitAxis(float px, float py, float pz, out float best)
        {
            int axis = 0;
            best = -px;
            if (-py > best)
            {
                best = -py;
                axis = 1;
            }
            if (-pz > best)
            {
                best = -pz;
                axis = 2;
            }
            return axis;
        }

        public static bool SphereVsTriangle(
            Vector3 center, float radius, Vector3 a, Vector3 b, Vector3 c,
            out Vector3 normal, out float depth, out Vector3 point)
        {
            point = ClosestPointOnTriangle(center, a, b, c);
            Vector3 diff = center - point;
            float distSq = diff.LengthSquared();
            if (distSq >= radius * radius)
            {
                normal = Vector3.Zero;
                depth = 0f;
                return false;
            }
            float dist = MathF.Sqrt(distSq);
            if (dist < 1e-6f)
            {
                Vector3 face = Cross(b - a, c - a);
                float len = face.Length();
                normal = len > 1e-6f ? face / len : Vector3.UnitY;
                depth = radius;
                return true;
            }
            normal = diff / dist;
            depth = radius - dist;
            return true;
        }

        public static Vector3 ClosestPointOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 ab = b - a;
            Vector3 ac = c - a;
            float d1 = Dot(ab, p - a);
            float d2 = Dot(ac, p - a);
            if (d1 <= 0f && d2 <= 0f)
            {
                return a;
            }
            float d3 = Dot(ab, p - b);
            float d4 = Dot(ac, p - b);
            if (d3 >= 0f && d4 <= d3)
            {
                return b;
            }
            float vc = d1 * d4 - d3 * d2;
            if (vc <= 0f && d1 >= 0f && d3 <= 0f)
            {
                return a + ab * (d1 / (d1 - d3));
            }
            float d5 = Dot(ab, p - c);
            float d6 = Dot(ac, p - c);
            if (d6 >= 0f && d5 <= d6)
            {
                return c;
            }
            float vb = d5 * d2 - d1 * d6;
            if (vb <= 0f && d2 >= 0f && d6 <= 0f)
            {
                return a + ac * (d2 / (d2 - d6));
            }
            float va = d3 * d6 - d5 * d4;
            if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f)
            {
                return b + (c - b) * ((d4 - d3) / ((d4 - d3) + (d5 - d6)));
            }
            float denom = 1f / (va + vb + vc);
            return a + ab * (vb * denom) + ac * (vc * denom);
        }

        public static float Clamp(float value, float min, float max)
        {
            if (value < min)
            {
                return min;
            }
            if (value > max)
            {
                return max;
            }
            return value;
        }
    }
}

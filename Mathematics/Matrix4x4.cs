
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace GlantiaMathLibrary.Mathematics
{
    /// <summary>
    /// 4x4 matrix stored row by row as 16 inline floats (64 contiguous bytes).
    /// Convention: column vectors, v' = M * v, so translation lives in column 3.
    /// Being a plain value type, copies are independent and the memory can be sent to the GPU as is.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Matrix4x4
    {
        public float m00, m01, m02, m03;
        public float m10, m11, m12, m13;
        public float m20, m21, m22, m23;
        public float m30, m31, m32, m33;

        public float this[int row, int col]
        {
            get => Unsafe.Add(ref m00, Index(row, col));
            set => Unsafe.Add(ref m00, Index(row, col)) = value;
        }

        private static int Index(int row, int col)
        {
            if ((uint)row > 3 || (uint)col > 3)
            {
                throw new ArgumentOutOfRangeException(row > 3 || row < 0 ? nameof(row) : nameof(col), "Row and column must be in the range 0..3.");
            }

            return row * 4 + col;
        }

        public Vector3 MultiplyPoint(Vector3 point)
        {
            float x = this[0, 0] * point.x + this[0, 1] * point.y + this[0, 2] * point.z + this[0, 3];
            float y = this[1, 0] * point.x + this[1, 1] * point.y + this[1, 2] * point.z + this[1, 3];
            float z = this[2, 0] * point.x + this[2, 1] * point.y + this[2, 2] * point.z + this[2, 3];
            float w = this[3, 0] * point.x + this[3, 1] * point.y + this[3, 2] * point.z + this[3, 3];

            if (w != 0f && w != 1f)
            {
                x /= w;
                y /= w;
                z /= w;
            }

            return new Vector3(x, y, z);
        }

        public Vector3 MultiplyVector(Vector3 vector)
        {
            float newX = this[0,0] * vector.x + this[0,1] * vector.y + this[0,2] * vector.z;
            float newY = this[1,0] * vector.x + this[1,1] * vector.y + this[1,2] * vector.z;
            float newZ = this[2,0] * vector.x + this[2,1] * vector.y + this[2,2] * vector.z;

            return new Vector3(newX,newY,newZ);
        }


        //PUBLIC API
        public static Matrix4x4 Identity()
        {
            Matrix4x4 identityMatrix =  new Matrix4x4();

            identityMatrix[0,0] = 1;
            identityMatrix[1,1] = 1;
            identityMatrix[2,2] = 1;
            identityMatrix[3,3] = 1;

            return identityMatrix;
        }

        public static Matrix4x4 Multiply(Matrix4x4 a, Matrix4x4 b)
        {
            Matrix4x4 result = new Matrix4x4();

            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    float sum = 0f;
                    for (int k = 0; k < 4; k++)
                    {
                        sum += a[row, k] * b[k, col];
                    }
                    result[row, col] = sum;
                }
            }

            return result;
        }

        public static Matrix4x4 Translate(Vector3 translation)
        {
            Matrix4x4 identity = Identity();

            identity[0,3] = translation.x;
            identity[1,3] = translation.y;
            identity[2,3] = translation.z;

            return identity;
        }

        public static Matrix4x4 Scale(Vector3 scale)
        {
            Matrix4x4 identity = Identity();

            identity[0,0] = scale.x;
            identity[1,1] = scale.y;
            identity[2,2] = scale.z;

            return identity;
        }

        public static Matrix4x4 RotateX(float radian)
        {
            Matrix4x4 identity = Identity();

            identity[1,1] = MathF.Cos(radian);
            identity[1,2] = MathF.Sin(radian) * -1;
            identity[2,1] = MathF.Sin(radian);
            identity[2,2] = MathF.Cos(radian);

            return identity;
        }

        public static Matrix4x4 RotateY(float radian)
        {
            Matrix4x4 identity = Identity();

            identity[0,0] = MathF.Cos(radian);
            identity[0,2] = MathF.Sin(radian);
            identity[2,0] = MathF.Sin(radian) * -1;
            identity[2,2] = MathF.Cos(radian);

            return identity;
        }

        public static Matrix4x4 RotateZ(float radian)
        {
            Matrix4x4 identity = Identity();

            identity[0,0] = MathF.Cos(radian);
            identity[0,1] = MathF.Sin(radian) * -1;
            identity[1,0] = MathF.Sin(radian);
            identity[1,1] = MathF.Cos(radian);

            return identity;
        }

        public static Matrix4x4 Rotate(float radX,float radY, float radZ)
        {
            return Multiply(Multiply(RotateZ(radZ),RotateY(radY)),RotateX(radX));
        }

        public static Matrix4x4 TRS(Vector3 translation , Vector3 rotation, Vector3 scale)
        {
            Matrix4x4 t = Translate(translation);
            Matrix4x4 r = Rotate(rotation.x,rotation.y,rotation.z);
            Matrix4x4 s = Scale(scale);

            return t * r * s;
        }

        public static Matrix4x4 View(Vector3 viewPos,Vector3 target)
        {
            Vector3 f = Vector3.Normalize(target - viewPos);
            Vector3 r = Vector3.Normalize(Vector3.Cross(f,Vector3.Up));
            Vector3 u = Vector3.Cross(r,f);

            Matrix4x4 viewMatrix = Identity();

            viewMatrix[0,0] = r.x;
            viewMatrix[0,1] = r.y;
            viewMatrix[0,2] = r.z;
            viewMatrix[0,3] = -1 * (Vector3.Dot(r,viewPos));
            viewMatrix[1,0] = u.x;
            viewMatrix[1,1] = u.y;
            viewMatrix[1,2] = u.z;
            viewMatrix[1,3] = -1 * (Vector3.Dot(u,viewPos));
            viewMatrix[2,0] = -1 * f.x;
            viewMatrix[2,1] = -1 * f.y;
            viewMatrix[2,2] = -1 * f.z;
            viewMatrix[2,3] = Vector3.Dot(f,viewPos);
            viewMatrix[3,0] = 0;
            viewMatrix[3,1] = 0;
            viewMatrix[3,2] = 0;
            viewMatrix[3,3] = 1;

            return viewMatrix;
        }

        public static Matrix4x4 Perspective(float fov, float aspect,float near, float far)
        {
            float t = MathF.Tan(fov / 2.0f);

            Matrix4x4 p = Identity();

            p[0,0] = 1 / (aspect * t);
            p[1,1] = 1 / t;
            p[2,2] = (far + near) / (far - near) * -1;
            p[2,3] = (2 * far * near) / (far - near) * -1;
            p[3,2] = -1;
            p[3, 3] = 0f;

            return p;
        }


        /// <summary>
        /// Returns the transpose: rows become columns, result[i, j] = m[j, i].
        /// </summary>
        public static Matrix4x4 Transpose(Matrix4x4 m)
        {
            Matrix4x4 result = new Matrix4x4();

            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    result[row, col] = m[col, row];
                }
            }

            return result;
        }

        /// <summary>
        /// Right-handed perspective projection for APIs whose clip-space depth is [0, 1] (Direct3D, Vulkan).
        /// Same as Perspective except row 2: view-space z = -near maps to depth 0 and z = -far maps to depth 1.
        /// Perspective (OpenGL convention) maps the same range to [-1, 1] instead.
        /// </summary>
        public static Matrix4x4 PerspectiveZeroToOne(float fov, float aspect, float near, float far)
        {
            float t = MathF.Tan(fov / 2.0f);

            Matrix4x4 p = new Matrix4x4();

            p[0, 0] = 1 / (aspect * t);
            p[1, 1] = 1 / t;
            p[2, 2] = -far / (far - near);
            p[2, 3] = -(far * near) / (far - near);
            p[3, 2] = -1;

            return p;
        }


        //*OPERATOR OVERLOADING
        public static Matrix4x4 operator *(Matrix4x4 left, Matrix4x4 right)
        {
            return Multiply(left, right);
        }
        
    }
}
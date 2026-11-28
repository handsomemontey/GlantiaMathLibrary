
using System.Numerics;

namespace GlantiaMathLibrary.Mathematics
{
    public struct Matrix4x4
    {
        public float[] elements;

        public Matrix4x4()
        {
            elements = new float[16];
        }
        
        public float this[int row, int col]
        {
            get => elements[row * 4 + col];
            set => elements[row * 4 + col] = value;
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

        
    }
}
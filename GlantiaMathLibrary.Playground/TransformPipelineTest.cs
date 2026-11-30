
using GlantiaMathLibrary.Mathematics;

namespace GlantiaMathLibrary.Playground
{
    internal static class TransformPipelineTest
    {
        public static void Run()
        {
            float DegToRad(float degrees) => degrees * (MathF.PI / 180f);

            // 1. Model (TRS): Nesneyi (0, 0, 0) merkezine koy, 30 derece Y ekseninde döndür, ölçeği 1 tut
            Vector3 translation = new Vector3(0f, 0f, 0f);
            Vector3 rotationRad = new Vector3(0f, DegToRad(30f), 0f);
            Vector3 scale = new Vector3(1f, 1f, 1f);

            Matrix4x4 model = Matrix4x4.TRS(translation, rotationRad, scale);

            // 2. View: Kamerayı (0, 0, 5) konumuna koy, (0, 0, 0) noktasına baktır
            Vector3 cameraPos = new Vector3(0f, 0f, 5f);
            Vector3 target = new Vector3(0f, 0f, 0f);
            Matrix4x4 view = Matrix4x4.View(cameraPos, target);

            // 3. Perspective: 60 derece FOV, 16:9 en-boy oranı, near = 0.1, far = 100
            float fovRad = DegToRad(60f);
            float aspect = 16f / 9f;
            float near = 0.1f;
            float far = 100f;
            Matrix4x4 proj = Matrix4x4.Perspective(fovRad, aspect, near, far);

            // Birleşik MVP matrisi: once Model -> sonra View -> en son Perspective
            Matrix4x4 mvp = proj * view * model;

            // Test noktaları
            Vector3 originPoint = new Vector3(0f, 0f, 0f);
            Vector3 rightPoint = new Vector3(1f, 0f, 0f);
            Vector3 farPoint = new Vector3(0f, 0f, -10f);

            // Adım adım ve tek seferde (MVP) kontrol
            Vector3 worldRight = model.MultiplyPoint(rightPoint);
            Vector3 viewRight = view.MultiplyPoint(worldRight);
            Vector3 ndcOrigin = mvp.MultiplyPoint(originPoint);
            Vector3 ndcRight = mvp.MultiplyPoint(rightPoint);
            Vector3 ndcFar = mvp.MultiplyPoint(farPoint);

            Console.WriteLine("=== 1. ADIM: MODEL (TRS) ===");
            Console.WriteLine($"Right (1,0,0) -> World: ({worldRight.x}, {worldRight.y}, {worldRight.z})");

            Console.WriteLine("\n=== 2. ADIM: VIEW (KAMERA) ===");
            Console.WriteLine($"Right -> View: ({viewRight.x}, {viewRight.y}, {viewRight.z})");

            Console.WriteLine("\n=== 3. ADIM: MVP + PERSPECTIVE DIVIDE ===");
            Console.WriteLine($"Origin (0,0,0) -> NDC: ({ndcOrigin.x}, {ndcOrigin.y}, {ndcOrigin.z})");
            Console.WriteLine($"Right  (1,0,0) -> NDC: ({ndcRight.x}, {ndcRight.y}, {ndcRight.z})");
            Console.WriteLine($"Far   (0,0,-10)-> NDC: ({ndcFar.x}, {ndcFar.y}, {ndcFar.z})");
        }
    }
}
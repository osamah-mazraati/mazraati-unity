using UnityEngine;

namespace Mazraati.Core
{
    /// <summary>
    /// Creates placeholder art from Unity primitives at runtime, with a material that works
    /// in URP and falls back to the built-in pipeline shader if URP is not the active one.
    /// </summary>
    public static class PrimitiveFactory
    {
        private static Shader cachedShader;

        public static Shader LitShader
        {
            get
            {
                if (cachedShader != null) return cachedShader;
                cachedShader = Shader.Find("Universal Render Pipeline/Lit");
                if (cachedShader == null) cachedShader = Shader.Find("Standard");
                if (cachedShader == null) cachedShader = Shader.Find("Legacy Shaders/Diffuse");
                return cachedShader;
            }
        }

        public static Material CreateMaterial(Color color)
        {
            Material material = new Material(LitShader);
            material.name = "Placeholder";
            ApplyColor(material, color);
            return material;
        }

        public static void ApplyColor(Material material, Color color)
        {
            if (material == null) return;
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.05f);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.05f);
        }

        public static void SetColor(Renderer renderer, Color color)
        {
            if (renderer == null) return;
            ApplyColor(renderer.material, color);
        }

        public static GameObject CreateBox(string name, Transform parent, Vector3 localPosition, Vector3 size, Color color)
        {
            return Create(PrimitiveType.Cube, name, parent, localPosition, size, color);
        }

        public static GameObject CreateSphere(string name, Transform parent, Vector3 localPosition, Vector3 size, Color color)
        {
            return Create(PrimitiveType.Sphere, name, parent, localPosition, size, color);
        }

        public static GameObject CreateCylinder(string name, Transform parent, Vector3 localPosition, Vector3 size, Color color)
        {
            return Create(PrimitiveType.Cylinder, name, parent, localPosition, size, color);
        }

        public static GameObject CreateEmpty(string name, Transform parent, Vector3 localPosition)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            return go;
        }

        private static GameObject Create(PrimitiveType type, string name, Transform parent, Vector3 localPosition, Vector3 size, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = size;

            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = CreateMaterial(color);
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }
            return go;
        }
    }
}

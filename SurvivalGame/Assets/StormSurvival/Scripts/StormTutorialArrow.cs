using UnityEngine;
using UnityEngine.Rendering;

namespace StormSurvival
{
    internal sealed class StormTutorialArrow : MonoBehaviour
    {
        private Mesh mesh;

        internal static StormTutorialArrow Build(StormWorld world, Transform parent)
        {
            var marker = new GameObject("Trailhead floating arrow");
            marker.transform.SetParent(parent, false);
            var arrow = marker.AddComponent<StormTutorialArrow>();
            arrow.mesh = CreateMesh();
            marker.AddComponent<MeshFilter>().sharedMesh = arrow.mesh;

            var renderer = marker.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = new[]
            {
                world.MakeMaterial(new Color(.045f, .033f, .019f)),
                world.MakeMaterial(new Color(1f, .77f, .23f), true)
            };
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            var fill = marker.AddComponent<Light>();
            fill.type = LightType.Point;
            fill.color = new Color(1f, .96f, .86f);
            fill.intensity = 1.35f;
            fill.range = 3f;
            fill.shadows = LightShadows.None;

            arrow.Hide();
            return arrow;
        }

        internal void ShowAt(Vector3 targetTop, Camera view)
        {
            float lift = .34f + Mathf.Sin(Time.time * 3.3f) * .10f;
            transform.position = targetTop + Vector3.up * lift;
            Vector3 towardCamera = view.transform.position - transform.position;
            towardCamera.y = 0f;
            if (towardCamera.sqrMagnitude > .001f)
                transform.rotation = Quaternion.LookRotation(towardCamera, Vector3.up);
            if (!gameObject.activeSelf) gameObject.SetActive(true);
        }

        internal void Hide()
        {
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }

        private static Mesh CreateMesh()
        {
            const float fillDepth = .02f;
            var arrowMesh = new Mesh
            {
                name = "Trailhead arrow silhouette",
                vertices = new[]
                {
                    new Vector3(0f, 0f, 0f),
                    new Vector3(-.43f, .43f, 0f),
                    new Vector3(-.17f, .43f, 0f),
                    new Vector3(-.17f, .93f, 0f),
                    new Vector3(.17f, .93f, 0f),
                    new Vector3(.17f, .43f, 0f),
                    new Vector3(.43f, .43f, 0f),
                    new Vector3(0f, .09f, fillDepth),
                    new Vector3(-.30f, .39f, fillDepth),
                    new Vector3(-.108f, .39f, fillDepth),
                    new Vector3(-.108f, .87f, fillDepth),
                    new Vector3(.108f, .87f, fillDepth),
                    new Vector3(.108f, .39f, fillDepth),
                    new Vector3(.30f, .39f, fillDepth)
                },
                subMeshCount = 2
            };
            arrowMesh.SetTriangles(new[] { 0, 6, 1, 2, 5, 4, 2, 4, 3 }, 0);
            arrowMesh.SetTriangles(new[] { 7, 13, 8, 9, 12, 11, 9, 11, 10 }, 1);
            arrowMesh.RecalculateNormals();
            return arrowMesh;
        }

        private void OnDestroy()
        {
            if (Application.isPlaying) Destroy(mesh);
            else DestroyImmediate(mesh);
        }
    }
}

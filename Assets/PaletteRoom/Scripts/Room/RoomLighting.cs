using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PaletteRoom
{
    /// <summary>
    /// Lights the virtual furniture so it sits in the real room: a soft, warm key light from high up (indoor
    /// light comes from above, so shadows stay short and under the pieces), a dim cool fill so shaded sides
    /// keep their shape and color, and a neutral ambient in place of the default blue sky. Shadows reach the
    /// real floor through a shadow-catcher plane, and each floor piece gets a soft contact shadow under its
    /// footprint, which keeps legs and bases from looking like they float.
    /// </summary>
    public class RoomLighting : MonoBehaviour
    {
        static readonly Color KeyColor = new Color(1f, 0.95f, 0.88f);   // warm white, like indoor light
        const float KeyIntensity = 1.15f;
        const float KeyPitch = 62f;
        const float KeyShadowStrength = 0.85f;
        static readonly Color FillColor = new Color(0.82f, 0.88f, 1f);  // cool, the sky-lit side of a room
        const float FillIntensity = 0.28f;

        static readonly Color AmbientSky = new Color(0.50f, 0.49f, 0.47f);
        static readonly Color AmbientEquator = new Color(0.40f, 0.38f, 0.36f);
        static readonly Color AmbientGround = new Color(0.22f, 0.20f, 0.18f);

        const float CastShadowAlpha = 0.45f;   // how much a cast shadow darkens the real floor
        const float ContactAlpha = 0.5f;       // and the contact shadow right under a piece
        const float ContactMargin = 0.12f;     // m the contact shadow spreads past the footprint, each side
        const float FloorLift = 0.002f;        // above the floor, so the plane doesn't fight the occluder

        RoomFurniture m_Room;
        FloorDetector m_Floor;
        Transform m_Catcher;
        Material m_ContactMaterial;
        readonly List<Transform> m_Contacts = new List<Transform>();

        public Light Key { get; private set; }

        public void Setup(RoomFurniture room, FloorDetector floor)
        {
            m_Room = room;
            m_Floor = floor;
            SetUpLights();
            var shader = Resources.Load<Shader>("Shaders/ShadowCatcher");
            if (shader == null)
            {
                Debug.LogWarning("[PaletteRoom] Shadow catcher shader not found; no shadows on the real floor.");
                return;
            }
            BuildCatcher(shader);
            m_ContactMaterial = new Material(shader) { name = "Contact Shadow", mainTexture = ContactTexture() };
            m_ContactMaterial.SetFloat("_ShadowAlpha", 0f);
            m_ContactMaterial.SetFloat("_ContactAlpha", ContactAlpha);
        }

        void SetUpLights()
        {
            foreach (var light in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (light.type == LightType.Directional && (Key == null || light.shadows != LightShadows.None))
                    Key = light;
            if (Key == null)
            {
                Key = new GameObject("Key Light").AddComponent<Light>();
                Key.type = LightType.Directional;
            }
            Key.color = KeyColor;
            Key.intensity = KeyIntensity;
            Key.shadows = LightShadows.Soft;
            Key.shadowStrength = KeyShadowStrength;
            Key.transform.rotation = Quaternion.Euler(KeyPitch, Key.transform.eulerAngles.y, 0f);
            RenderSettings.sun = Key;

            var fill = new GameObject("Fill Light").AddComponent<Light>();
            fill.transform.SetParent(transform, false);
            fill.type = LightType.Directional;
            fill.color = FillColor;
            fill.intensity = FillIntensity;
            fill.shadows = LightShadows.None;
            // From low on the opposite side, lighting what the key leaves in shade.
            fill.transform.rotation = Quaternion.Euler(25f, Key.transform.eulerAngles.y + 180f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = AmbientSky;
            RenderSettings.ambientEquatorColor = AmbientEquator;
            RenderSettings.ambientGroundColor = AmbientGround;
            Debug.Log("[PaletteRoom] Room lighting set: warm key, cool fill, neutral ambient, floor shadows.");
        }

        void BuildCatcher(Shader shader)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "Floor Shadow Catcher";
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            go.transform.localScale = new Vector3(30f, 30f, 1f);
            var r = go.GetComponent<MeshRenderer>();
            var mat = new Material(shader) { name = "Floor Shadow Catcher" };
            mat.SetFloat("_ShadowAlpha", CastShadowAlpha);
            mat.SetFloat("_ContactAlpha", 0f);
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = true;
            m_Catcher = go.transform;
        }

        Transform NewContact()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "Contact Shadow";
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(transform, false);
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = m_ContactMaterial;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            m_Contacts.Add(go.transform);
            return go.transform;
        }

        void LateUpdate()
        {
            if (m_Floor == null || m_Catcher == null)
                return;
            float y = m_Floor.FloorY + FloorLift;
            // The plane follows the user, so it always covers the room around them.
            var head = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
            m_Catcher.SetPositionAndRotation(new Vector3(head.x, y, head.z), Quaternion.Euler(90f, 0f, 0f));

            int used = 0;
            if (m_Room != null)
            {
                foreach (var item in m_Room.Items)
                {
                    if (item == null || !item.BlocksFloor || !item.gameObject.activeInHierarchy)
                        continue;
                    foreach (var footprint in item.CurrentFootprints)
                    {
                        var contact = used < m_Contacts.Count ? m_Contacts[used] : NewContact();
                        used++;
                        contact.gameObject.SetActive(true);
                        var centre = new Vector3(footprint.centre.x, y + 0.0005f, footprint.centre.y);
                        float yaw = Mathf.Atan2(footprint.axisX.y, footprint.axisX.x) * -Mathf.Rad2Deg;
                        contact.SetPositionAndRotation(centre, Quaternion.Euler(90f, yaw, 0f));
                        contact.localScale = new Vector3(footprint.half.x * 2f + 2f * ContactMargin, footprint.half.y * 2f + 2f * ContactMargin, 1f);
                    }
                }
            }
            for (int i = used; i < m_Contacts.Count; i++)
                if (m_Contacts[i].gameObject.activeSelf)
                    m_Contacts[i].gameObject.SetActive(false);
        }

        /// <summary>A rounded rectangle that is darkest in the middle and fades out at the edges.</summary>
        static Texture2D ContactTexture()
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { name = "Contact Shadow", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // Distance to the edge of a box, 0 at the border and 1 well inside.
                float u = Mathf.Abs((x + 0.5f) / size * 2f - 1f), v = Mathf.Abs((y + 0.5f) / size * 2f - 1f);
                float edge = 1f - Mathf.Pow(Mathf.Pow(u, 4f) + Mathf.Pow(v, 4f), 0.25f);
                float a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(edge / 0.45f));
                px[y * size + x] = new Color32(0, 0, 0, (byte)(a * 255f));
            }
            tex.SetPixels32(px);
            tex.Apply(true, true);
            return tex;
        }
    }
}

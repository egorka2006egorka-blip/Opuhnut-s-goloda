using System.Collections;
using UnityEngine;

/// <summary>Одноразовая сценка за кодовой дверью котельной.</summary>
public sealed class BoilerRoomTeaScene : MonoBehaviour
{
    [SerializeField] Transform table;
    [SerializeField] Transform chair;

    static readonly Vector3 SpoutTip = new Vector3(-0.15f, 0.13f, 0f);

    Transform staging, head, kettle, mug, tea, stream;
    Transform leftUpper, leftFore, leftHand, rightUpper, rightFore, rightHand;
    AudioSource voice;
    AudioClip recording;
    Vector3 kettleRest, mugRest;
    bool started;

    public void SetFurniture(Transform roomTable, Transform roomChair)
    {
        table = roomTable;
        chair = roomChair;
    }

    void Start()
    {
        if (table == null || chair == null) return;
        Bounds tabletop = table.GetComponent<Renderer>().bounds;
        Bounds seat = chair.GetComponent<Renderer>().bounds;
        Vector3 forward = Vector3.ProjectOnPlane(tabletop.center - seat.center, Vector3.up);
        staging = new GameObject("BoilerRoom_Guest").transform;
        staging.SetPositionAndRotation(new Vector3(seat.center.x, seat.min.y, seat.center.z),
                                       Quaternion.LookRotation(forward));
        // The GLB basement root may be rotated or mirrored. Keep prop dimensions in metres.
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(staging.gameObject, gameObject.scene);

        var shirt = RuntimeMaterials.Create(new Color(0.29f, 0.13f, 0.33f));
        var trousers = RuntimeMaterials.Create(new Color(0.09f, 0.10f, 0.14f));
        var shoes = RuntimeMaterials.Create(new Color(0.045f, 0.036f, 0.035f));
        var skin = RuntimeMaterials.Create(new Color(0.63f, 0.38f, 0.30f));
        var hair = RuntimeMaterials.Create(new Color(0.04f, 0.10f, 0.25f));

        Part(staging, "Torso", PrimitiveType.Sphere, new Vector3(0, 0.73f, -0.035f), new Vector3(0.44f, 0.55f, 0.29f), shirt);
        Part(staging, "Neck", PrimitiveType.Cylinder, new Vector3(0, 1.01f, -0.03f), new Vector3(0.12f, 0.08f, 0.12f), skin);
        head = Node(staging, "Head", new Vector3(0, 1.15f, -0.01f));
        Part(head, "Skull", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.235f, 0.30f, 0.235f), skin);
        Part(head, "Hair", PrimitiveType.Sphere, new Vector3(0, 0.095f, -0.013f), new Vector3(0.24f, 0.17f, 0.225f), hair);
        AddPortrait(Resources.Load<Texture2D>("BoilerRoom/Portrait"));

        foreach (float x in new[] { -0.11f, 0.11f })
        {
            Segment(Part(staging, "Thigh", PrimitiveType.Capsule, Vector3.zero, Vector3.one, trousers),
                    new Vector3(x, 0.49f, -0.04f), new Vector3(x, 0.46f, 0.32f), 0.15f);
            Segment(Part(staging, "Shin", PrimitiveType.Capsule, Vector3.zero, Vector3.one, trousers),
                    new Vector3(x, 0.46f, 0.32f), new Vector3(x, 0.10f, 0.32f), 0.125f);
            Part(staging, "Shoe", PrimitiveType.Sphere, new Vector3(x, 0.065f, 0.38f), new Vector3(0.13f, 0.11f, 0.23f), shoes);
        }

        leftUpper = Part(staging, "Left upper arm", PrimitiveType.Capsule, Vector3.zero, Vector3.one, shirt);
        rightUpper = Part(staging, "Right upper arm", PrimitiveType.Capsule, Vector3.zero, Vector3.one, shirt);
        leftFore = Part(staging, "Left forearm", PrimitiveType.Capsule, Vector3.zero, Vector3.one, shirt);
        rightFore = Part(staging, "Right forearm", PrimitiveType.Capsule, Vector3.zero, Vector3.one, shirt);
        leftHand = Part(staging, "Left hand", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.087f, 0.078f, 0.10f), skin);
        rightHand = Part(staging, "Right hand", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.087f, 0.078f, 0.10f), skin);

        Vector3 surface = staging.InverseTransformPoint(new Vector3(tabletop.center.x, tabletop.max.y, tabletop.center.z));
        kettleRest = surface + new Vector3(0.24f, 0.10f, -0.10f);
        mugRest = surface + new Vector3(-0.10f, 0.053f, -0.17f);
        var enamel = RuntimeMaterials.Create(new Color(0.16f, 0.44f, 0.41f), 0.65f);
        var ceramic = RuntimeMaterials.Create(new Color(0.91f, 0.82f, 0.64f), 0.55f);
        var liquid = RuntimeMaterials.Create(new Color(0.37f, 0.16f, 0.045f), 0.72f);

        kettle = Node(staging, "Teapot", kettleRest);
        Part(kettle, "Body", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.25f, 0.20f, 0.23f), enamel);
        Part(kettle, "Lid", PrimitiveType.Sphere, Vector3.up * 0.085f, new Vector3(0.14f, 0.045f, 0.14f), enamel);
        Part(kettle, "Knob", PrimitiveType.Sphere, Vector3.up * 0.116f, Vector3.one * 0.042f, enamel);
        Bar(kettle, "Spout", new Vector3(-0.083f, 0, 0), SpoutTip, 0.045f, enamel);
        Handle(kettle, new Vector3(0.115f, 0.012f, 0), 0.068f, 0.022f, enamel);

        mug = Node(staging, "Mug", mugRest);
        Part(mug, "Base", PrimitiveType.Cylinder, Vector3.down * 0.044f, new Vector3(0.096f, 0.009f, 0.096f), ceramic);
        for (int i = 0; i < 16; i++)
        {
            float angle = i * 22.5f;
            Vector3 offset = Quaternion.Euler(0, angle, 0) * Vector3.forward * 0.047f;
            Part(mug, "Wall", PrimitiveType.Cube, offset, new Vector3(0.0195f, 0.096f, 0.007f), ceramic)
                .localRotation = Quaternion.Euler(0, angle, 0);
        }
        Handle(mug, new Vector3(-0.054f, 0, 0), 0.031f, 0.011f, ceramic);
        tea = Part(mug, "Tea", PrimitiveType.Cylinder, Vector3.down * 0.037f, new Vector3(0.086f, 0.002f, 0.086f), liquid);
        tea.gameObject.SetActive(false);
        stream = Part(staging, "Pouring tea", PrimitiveType.Cylinder, Vector3.zero, Vector3.one, liquid);
        stream.gameObject.SetActive(false);
        PoseArms();

        voice = head.gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.spatialBlend = 0.75f;
        voice.minDistance = 2f;
        voice.maxDistance = 18f;
        recording = Resources.Load<AudioClip>("BoilerRoom/News");
    }

    public void Play()
    {
        if (started || staging == null) return;
        started = true;
        StartCoroutine(Perform());
    }

    // Cue positions in seconds from the start of News.mp3.
    const float OpeningSpeechEnd = 2.35f;
    const float PourStart = 4.82f;
    const float PourEnd = 7.30f;
    const float SipStart = 8.15f;
    const float SipEnd = 10.67f;
    const float ClosingSpeechStart = 13.65f;

    IEnumerator Perform()
    {
        if (recording == null)
        {
            Debug.LogWarning("BoilerRoomTeaScene: missing BoilerRoom/News audio.", this);
            yield break;
        }

        yield return new WaitForSeconds(0.7f);
        voice.clip = recording;
        voice.volume = GameSettings.VoiceVolume;
        voice.Play();
        DialogueSystem.ShowText("Гость", "Важнейшая новость сегодняшнего дня", OpeningSpeechEnd);

        bool closingSubtitleShown = false;
        while (voice.isPlaying || AudioListener.pause)
        {
            if (!AudioListener.pause)
            {
                float time = voice.timeSamples / (float)recording.frequency;
                PoseAt(time);
                if (!closingSubtitleShown && time >= ClosingSpeechStart)
                {
                    DialogueSystem.ShowText("Гость", "Путин бомба взрыв чечня", recording.length - time);
                    closingSubtitleShown = true;
                }
            }
            yield return null;
        }
        PoseAt(recording.length);
        head.localRotation = Quaternion.identity;
    }

    void PoseAt(float time)
    {
        Vector3 pour = mugRest + new Vector3(0.20f, 0.24f, 0);
        float liftKettle = Progress(time, 4.15f, PourStart) * (1f - Progress(time, PourEnd, 7.57f));
        float tiltKettle = Progress(time, 4.48f, PourStart) * (1f - Progress(time, PourEnd, 7.55f));
        kettle.localPosition = Vector3.Lerp(kettleRest, pour, liftKettle);
        kettle.localRotation = Quaternion.Euler(0, 0, 58f * tiltKettle);

        bool pouring = time >= PourStart && time < PourEnd;
        stream.gameObject.SetActive(pouring);
        if (pouring)
            Segment(stream, staging.InverseTransformPoint(kettle.TransformPoint(SpoutTip)),
                    mugRest + Vector3.up * 0.035f, 0.014f);
        tea.gameObject.SetActive(time >= PourStart);
        float teaLevel = Mathf.Lerp(-0.037f, 0.022f, Progress(time, PourStart, PourEnd));
        tea.localPosition = Vector3.up * (teaLevel - 0.022f * Progress(time, SipStart, SipEnd));

        float liftMug = Progress(time, 7.57f, SipStart) * (1f - Progress(time, SipEnd, 11.24f));
        // Tilt on the two audible sips, then return the mug to the same spot.
        float firstSip = Progress(time, SipStart - 0.15f, SipStart) * (1f - Progress(time, 8.49f, 8.78f));
        float secondSip = Progress(time, 9.83f, 10.12f) * (1f - Progress(time, 10.49f, SipEnd));
        float tiltMug = Mathf.Max(firstSip, secondSip);
        mug.localPosition = Vector3.Lerp(mugRest, new Vector3(-0.035f, 1.077f, 0.154f), liftMug);
        mug.localRotation = Quaternion.Euler(-28f * tiltMug, 0, 0);

        bool speaking = time < OpeningSpeechEnd || time >= ClosingSpeechStart;
        head.localRotation = Quaternion.Euler(speaking ? Mathf.Sin(time * 16f) * 2.5f : 8f * tiltMug, 0, 0);
        PoseArms();
    }

    static float Progress(float time, float start, float end) =>
        Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, time));

    void PoseArms()
    {
        PoseArm(leftUpper, leftFore, leftHand, -1, mug.TransformPoint(new Vector3(-0.08f, 0, 0)));
        PoseArm(rightUpper, rightFore, rightHand, 1, kettle.TransformPoint(new Vector3(0.16f, 0.012f, 0)));
    }

    void PoseArm(Transform upper, Transform fore, Transform hand, float side, Vector3 target)
    {
        Vector3 shoulder = new Vector3(side * 0.19f, 0.91f, -0.01f);
        Vector3 grip = staging.InverseTransformPoint(target);
        Vector3 elbow = Vector3.Lerp(shoulder, grip, 0.42f) + new Vector3(side * 0.075f, -0.12f, -0.025f);
        Segment(upper, shoulder, elbow, 0.105f);
        Segment(fore, elbow, grip, 0.087f);
        hand.localPosition = grip;
    }

    void AddPortrait(Texture2D photo)
    {
        if (photo == null) return;
        var portrait = Node(head, "Portrait", new Vector3(0, 0, 0.035f));
        const int sides = 32;
        var vertices = new Vector3[sides + 1];
        var uv = new Vector2[vertices.Length];
        var triangles = new int[sides * 3];
        vertices[0] = new Vector3(0, 0, 0.097f);
        uv[0] = new Vector2(0.514f, 0.477f);
        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2 / sides;
            float x = Mathf.Cos(angle), y = Mathf.Sin(angle);
            vertices[i + 1] = new Vector3(x * 0.105f, y * 0.148f, 0.044f);
            uv[i + 1] = uv[0] + new Vector2(x * 0.205f, y * 0.465f);
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = (i + 1) % sides + 1;
        }
        var mesh = new Mesh { name = "Guest portrait", vertices = vertices, uv = uv, triangles = triangles };
        mesh.RecalculateNormals();
        portrait.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        var material = RuntimeMaterials.Create(Color.white, 0.12f, emission: Color.white * 0.22f);
        material.SetTexture("_BaseMap", photo);
        material.SetTexture("_EmissionMap", photo);
        portrait.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    static void Handle(Transform parent, Vector3 center, float radius, float width, Material material)
    {
        Vector3 previous = center + Vector3.up * radius;
        float side = Mathf.Sign(center.x);
        for (int i = 1; i <= 8; i++)
        {
            float angle = i * Mathf.PI / 8;
            Vector3 next = center + new Vector3(side * Mathf.Sin(angle), Mathf.Cos(angle), 0) * radius;
            Bar(parent, "Handle", previous, next, width, material);
            previous = next;
        }
    }

    static void Bar(Transform parent, string name, Vector3 from, Vector3 to, float width, Material material)
    {
        Segment(Part(parent, name, PrimitiveType.Cylinder, Vector3.zero, Vector3.one, material), from, to, width);
    }

    static void Segment(Transform t, Vector3 from, Vector3 to, float width)
    {
        Vector3 delta = to - from;
        t.localPosition = (from + to) * 0.5f;
        t.localRotation = Quaternion.FromToRotation(Vector3.up, delta);
        t.localScale = new Vector3(width, delta.magnitude * 0.5f, width);
    }

    static Transform Part(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        Destroy(part.GetComponent<Collider>());
        Transform t = part.transform;
        t.SetParent(parent, false);
        t.localPosition = position;
        t.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        return t;
    }

    static Transform Node(Transform parent, string name, Vector3 position)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = position;
        return t;
    }

    void OnDestroy()
    {
        if (staging != null) Destroy(staging.gameObject);
    }
}

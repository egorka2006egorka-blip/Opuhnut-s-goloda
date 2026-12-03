using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Красный стул в обеденном зале и спрятанный бургер на раздаче.</summary>
public sealed class RedCanteenChair : Interactable
{
    Collider[] chairColliders;

    public override string Prompt => "Сесть на красный стул";
    public override Vector3 Focus => transform.TransformPoint(0f, 0.53f, 0.03f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded -= Install;
        SceneManager.sceneLoaded += Install;
        Install(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    static void Install(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Canteen" || !scene.isLoaded) return;
        Transform oldChair = null, table = null, register = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "RedChair_Secret" || root.name == "ChickenBurger_Secret") return;
            foreach (Transform item in root.GetComponentsInChildren<Transform>(false))
            {
                if (item.name == "Chair_002" && item.parent != null && item.parent.name == "Chairs") oldChair = item;
                else if (item.name == "Table_001" && item.parent != null && item.parent.name == "Tables") table = item;
                else if (item.name == "CashRegister" && item.parent != null && item.parent.name == "Line_Right_06_C") register = item;
            }
        }

        if (oldChair != null && table != null)
        {
            var prefab = Resources.Load<GameObject>("CanteenSecrets/RedChair_LowPoly");
            if (prefab != null)
            {
                Bounds original = oldChair.GetComponentInChildren<Renderer>().bounds;
                Vector3 outward = Vector3.ProjectOnPlane(original.center - table.GetComponentInChildren<Renderer>().bounds.center, Vector3.up);
                // Open side towards the aisle; the back faces the original table.
                Vector3 forward = Vector3.Dot(outward, oldChair.forward) > 0f ? oldChair.forward : -oldChair.forward;
                var chair = new GameObject("RedChair_Secret");
                SceneManager.MoveGameObjectToScene(chair, scene);
                Vector3 floor = new Vector3(original.center.x, original.min.y, original.center.z);
                chair.transform.SetPositionAndRotation(floor + forward * 0.22f, Quaternion.LookRotation(forward));
                var model = Instantiate(prefab, chair.transform, false);
                model.transform.localScale = Vector3.one * 0.86f;
                foreach (var mesh in model.GetComponentsInChildren<MeshFilter>())
                {
                    if (mesh.sharedMesh == null) continue;
                    mesh.gameObject.AddComponent<MeshCollider>().sharedMesh = mesh.sharedMesh;
                }
                var seat = chair.AddComponent<RedCanteenChair>();
                seat.range = 2f;
                seat.chairColliders = chair.GetComponentsInChildren<Collider>();
                oldChair.gameObject.SetActive(false);
            }
        }

        if (register != null)
        {
            var prefab = Resources.Load<GameObject>("CanteenSecrets/ChickenBurger");
            if (prefab != null)
            {
                // On the cashier's countertop, behind the cash register as seen from the dining hall.
                var burger = new GameObject("ChickenBurger_Secret");
                SceneManager.MoveGameObjectToScene(burger, scene);
                burger.transform.SetPositionAndRotation(register.TransformPoint(0.31f, 0.005f, -0.10f), register.rotation);
                Instantiate(prefab, burger.transform, false);
            }
        }
    }

    public override void Interact(GameObject player)
    {
        var controller = player.GetComponent<FirstPersonController>();
        controller?.TrySit(this, chairColliders);
    }
}

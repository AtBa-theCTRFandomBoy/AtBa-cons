using UnityEngine;

/// <summary>
/// Builds a small playable 2.5D platformer when the project starts.
/// Open this folder in Unity and press Play in any scene.
/// </summary>
public sealed class PlatformerGame : MonoBehaviour
{
    private static bool hasWon;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartGame()
    {
        if (GameObject.Find("AtBa Platformer Game") != null)
            return;

        var game = new GameObject("AtBa Platformer Game");
        game.AddComponent<PlatformerGame>();
        game.AddComponent<CameraFollow>();
        BuildLevel(game.transform);
    }

    private static void BuildLevel(Transform parent)
    {
        CreateBlock(parent, "Ground", new Vector3(0f, -1f, 0f), new Vector3(24f, 1f, 3f), new Color(0.20f, 0.55f, 0.30f));
        CreateBlock(parent, "Platform 1", new Vector3(3f, 1f, 0f), new Vector3(4f, 0.5f, 2f), new Color(0.35f, 0.65f, 0.85f));
        CreateBlock(parent, "Platform 2", new Vector3(8f, 3f, 0f), new Vector3(4f, 0.5f, 2f), new Color(0.35f, 0.65f, 0.85f));
        CreateBlock(parent, "Platform 3", new Vector3(13f, 1f, 0f), new Vector3(4f, 0.5f, 2f), new Color(0.35f, 0.65f, 0.85f));

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.SetParent(parent);
        player.transform.position = new Vector3(-8f, 1f, 0f);
        player.GetComponent<Renderer>().material.color = new Color(1f, 0.55f, 0.15f);
        var body = player.AddComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        player.AddComponent<PlayerController>();

        var finish = CreateBlock(parent, "Finish", new Vector3(18f, 1f, 0f), new Vector3(1f, 2f, 2f), new Color(1f, 0.85f, 0.15f));
        finish.GetComponent<Collider>().isTrigger = true;
        finish.AddComponent<FinishLine>();

        var camera = Camera.main;
        if (camera == null)
        {
            var cameraObject = new GameObject("Main Camera");
            camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
        }
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.transform.position = new Vector3(0f, 3f, -16f);
        camera.transform.rotation = Quaternion.identity;
        camera.backgroundColor = new Color(0.48f, 0.75f, 0.95f);
    }

    private static GameObject CreateBlock(Transform parent, string objectName, Vector3 position, Vector3 scale, Color color)
    {
        var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = objectName;
        block.transform.SetParent(parent);
        block.transform.position = position;
        block.transform.localScale = scale;
        block.GetComponent<Renderer>().material.color = color;
        return block;
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(16f, 16f, 520f, 30f), "ATBA PLATFORMER  |  Move: A/D or ←/→   Jump: Space / W / ↑");
        if (hasWon)
        {
            var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 30, fontStyle = FontStyle.Bold };
            GUI.Label(new Rect(0f, 70f, Screen.width, 50f), "You reached the finish!", style);
        }
    }

    private sealed class PlayerController : MonoBehaviour
    {
        private Rigidbody body;
        private const float Speed = 7f;
        private const float JumpForce = 8f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                var bounds = GetComponent<Collider>().bounds;
                var grounded = Physics.Raycast(new Vector3(bounds.center.x, bounds.min.y + 0.06f, bounds.center.z), Vector3.down, 0.18f);
                if (grounded)
                {
                    var velocity = body.velocity;
                    velocity.y = JumpForce;
                    body.velocity = velocity;
                }
            }
        }

        private void FixedUpdate()
        {
            var horizontal = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal += 1f;
            var velocity = body.velocity;
            velocity.x = horizontal * Speed;
            body.velocity = velocity;
        }
    }

    private sealed class CameraFollow : MonoBehaviour
    {
        private Transform target;

        private void LateUpdate()
        {
            if (target == null)
            {
                var player = GameObject.Find("Player");
                if (player != null) target = player.transform;
            }
            if (target == null) return;

            var desired = new Vector3(target.position.x, 3f, -16f);
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * 5f);
        }
    }

    private sealed class FinishLine : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.name == "Player") hasWon = true;
        }
    }
}

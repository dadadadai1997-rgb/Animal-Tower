using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class CubeSpawnerAdjustable : MonoBehaviour
{
    public List<GameObject> cubePrefabs; // ここをListに変更！！（複数Prefab登録）
    public Transform headTransform;
    public float spawnHeight = 1.5f;
    public float moveSpeed = 0.5f;

    public GameObject linePrefab;
    private GameObject currentLine;
    private LineRenderer lineRenderer;

    private GameObject currentCube;
    private bool wasPressed = false;
    private InputDevice rightController;

    public Color validColor = Color.green;
    public Color invalidColor = Color.red;

    public GameStartController gameManager;
    public Transform floorTransform;
    public float fallThreshold = 1.0f;

    private List<GameObject> spawnedCubes = new List<GameObject>();

    void Start()
    {
        var devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0)
        {
            rightController = devices[0];
        }
    }

    void Update()
    {
        if (!rightController.isValid || headTransform == null)
            return;

        // 落下チェック
        foreach (var cube in spawnedCubes)
        {
            if (cube != null && cube.transform.position.y < floorTransform.position.y - fallThreshold)
            {
                if (gameManager != null)
                    gameManager.FailGame();
                return;
            }
        }

        if (rightController.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
        {
            if (triggerValue > 0.8f && !wasPressed)
            {
                Vector3 spawnPosition = new Vector3(
                    headTransform.position.x,
                    0f + spawnHeight,
                    headTransform.position.z
                ) + headTransform.forward * 0.1f;

                // ★ ランダムでPrefab選択
                GameObject prefabToSpawn = GetRandomPrefab();
                if (prefabToSpawn == null)
                    return;

                currentCube = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

                var rb = currentCube.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.isKinematic = true;

                spawnedCubes.Add(currentCube);

                if (linePrefab != null)
                {
                    currentLine = Instantiate(linePrefab);
                    lineRenderer = currentLine.GetComponent<LineRenderer>();
                }

                wasPressed = true;
            }

            if (triggerValue > 0.8f && currentCube != null)
            {
                if (rightController.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
                {
                    Vector3 move = new Vector3(axis.x, 0f, axis.y) * moveSpeed * Time.deltaTime;
                    currentCube.transform.position += move;
                }

                if (lineRenderer != null)
                {
                    Ray ray = new Ray(currentCube.transform.position, Vector3.down);
                    RaycastHit[] hits = Physics.RaycastAll(ray, 10f);

                    Vector3 top = currentCube.transform.position;
                    Vector3 bottom = top + Vector3.down * 10f;

                    bool foundFloor = false;

                    foreach (var hit in hits)
                    {
                        if (hit.collider.CompareTag("Floor"))
                        {
                            bottom = hit.point + Vector3.up * 0.01f;
                            foundFloor = true;
                            break;
                        }
                    }

                    lineRenderer.SetPosition(0, top);
                    lineRenderer.SetPosition(1, bottom);

                    if (foundFloor)
                        lineRenderer.material.color = validColor;
                    else
                        lineRenderer.material.color = invalidColor;
                }
            }

            if (triggerValue < 0.2f && wasPressed)
            {
                if (currentCube != null)
                {
                    var rb = currentCube.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.velocity = Vector3.zero;
                        rb.angularVelocity = Vector3.zero;
                        rb.isKinematic = false;
                    }
                }

                if (currentLine != null)
                {
                    Destroy(currentLine);
                    currentLine = null;
                    lineRenderer = null;
                }

                currentCube = null;
                wasPressed = false;
            }
        }
    }

    // ★ ランダムでPrefabを取得する関数
    private GameObject GetRandomPrefab()
    {
        if (cubePrefabs == null || cubePrefabs.Count == 0)
            return null;

        int index = Random.Range(0, cubePrefabs.Count);
        return cubePrefabs[index];
    }
}

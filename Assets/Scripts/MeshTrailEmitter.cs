using UnityEngine;
using System.Collections;
using DG.Tweening;

public class MeshTrailEmitter : MonoBehaviour
{
    public static MeshTrailEmitter Instance;
    public Color FinalColor = Color.blue;
    public Color InitialColor=Color.white;
    [Header("Trail Settings")]
    public float spawnInterval = 0.05f;
    public float spawnMinInterval = 0.05f;
    public float trailLifetime = 0.4f;
    public float minAlpha = 0.05f;
    [Header("Hierarchy")]
    public Transform trailParent;

    private SkinnedMeshRenderer skinnedMesh;
    private MeshRenderer meshRenderer;
    private bool emitting;
    private float spawnMaxInterval;

    void Awake()
    {
        Instance = this;
        skinnedMesh = GetComponentInChildren<SkinnedMeshRenderer>();
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        spawnMaxInterval = spawnInterval;
    }
    private void Update()
    {

        if (spawnInterval < 0.05 && LevelController.instance.scoreInRow > 1)
            StartTrail();
        else
            StopTrail();
        if (spawnInterval>= spawnMinInterval)
            spawnInterval -= Time.deltaTime;
    }
    private void OnEnable()
    {
        StartTrail();
    }
    private void OnDisable()
    {
        StopTrail();
    }
    public void StartTrail()
    {
        if (!emitting)
            StartCoroutine(EmitTrail());
    }

    public void StopTrail()
    {
        emitting = false;
        meshRenderer.material.DOColor(InitialColor, 0.02f);
    }

    IEnumerator EmitTrail()
    {
        emitting = true;
        AudioController.Instance.PlaySFXAudio("Speed");
        meshRenderer.material.DOColor(FinalColor, 0.02f);
        while (emitting)
        {
            CreateAfterImage();
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    public void SetMaxValue() => spawnInterval = spawnMaxInterval;

    void CreateAfterImage()
    {
        GameObject ghost = new GameObject("MeshTrailGhost");
        ghost.transform.SetParent(trailParent != null ? trailParent : null);
        ghost.transform.SetPositionAndRotation(transform.position, transform.rotation);
        ghost.transform.localScale = transform.localScale;

        Mesh mesh = new Mesh();

        if (skinnedMesh != null)
        {
            skinnedMesh.BakeMesh(mesh);
            var mf = ghost.AddComponent<MeshFilter>();
            mf.mesh = mesh;

            var mr = ghost.AddComponent<MeshRenderer>();
            mr.material = skinnedMesh.material;
        }
        else if (meshRenderer != null)
        {
            var sourceMF = meshRenderer.GetComponent<MeshFilter>();
            if (!sourceMF) return;

            var mf = ghost.AddComponent<MeshFilter>();
            mf.mesh = sourceMF.mesh;

            var mr = ghost.AddComponent<MeshRenderer>();
            mr.material = meshRenderer.material;
        }

        ghost.AddComponent<MeshTrailGhost>()
             .Init(trailLifetime, minAlpha);
    }
}
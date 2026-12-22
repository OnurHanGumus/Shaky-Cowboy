using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;
using static DesertVista;

public class SkyboxController : MonoBehaviour
{
    [Inject] private LevelSignals _levels { get; set; }
    [SerializeField] private List<Material> skyboxes;
    [SerializeField] private Light keyLight;
    [SerializeField] private MeshRenderer street, desert;
    [SerializeField] private Transform player;
    [SerializeField] private Shader sceneryShader, sandShader;

    private Mesh _vista, _contact;
    private readonly DesertVista _landscape = new DesertVista();
    private Material _details, _sand;
    private int _current = -1;

    // Daylight, clear afternoon, gold, sunset and moonlight in the existing skybox order.
    private static readonly int[] Horizon = { 0xffda9e, 0xffcd93, 0xffb574, 0xf59475, 0x88719c };
    private static readonly int[] Sand = { 0xeab16d, 0xf1b969, 0xf0ac63, 0xe9a767, 0x947282 };
    private static readonly int[] Clay = { 0xac5632, 0xb95f39, 0xac482b, 0x89434a, 0x513d5b };
    private static readonly int[] Sunlight = { 0xffe7c2, 0xffedcf, 0xffcf99, 0xffbc9f, 0xc7cdff };

    private void Awake()
    {
        _details = new Material(sceneryShader);
        _sand = new Material(sandShader);
        _sand.SetTexture("_BaseMap", street.sharedMaterial.GetTexture("_BaseMap"));
        street.sharedMaterial = desert.sharedMaterial = _sand;
        _vista = new Mesh { name = "Sandstone skyline and street" };
        _contact = new Mesh { name = "Contact shadow" };
        _landscape.BuildContact(_contact);
        Draw(_vista, transform, Vector3.zero);
        Contact(player);
    }

    private void OnEnable() => _levels.onLevelLoaded += DressLevel;
    private void OnDisable() => _levels.onLevelLoaded -= DressLevel;

    private void DressLevel(GameObject level)
    {
        foreach (var enemy in level.GetComponentsInChildren<EnemyManager>())
            Contact(enemy.transform);

        int index = (_levels.onGetLevelId() - 1) % skyboxes.Count;
        if (_current == index) return;
        _current = index;
        RenderSettings.skybox = skyboxes[index];
        int phase = index % Horizon.Length;
        var haze = RGB(Horizon[phase]);
        var sand = RGB(Sand[phase]);
        bool night = phase == 4;
        keyLight.color = RGB(Sunlight[phase]);
        keyLight.intensity = night ? .91f : 1.22f;
        RenderSettings.fogColor = Color.Lerp(haze, RGB(0xb37c75), .21f);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = RGB(night ? 0x8791c0 : 0xb7d9fa);
        RenderSettings.ambientEquatorColor = RGB(night ? 0x907698 : 0xd6b6a3);
        RenderSettings.ambientGroundColor = RGB(night ? 0x503753 : 0x955645);
        _sand.SetColor("_Sunlit", sand);
        _sand.SetColor("_Shade", RGB(Clay[phase]));
        _landscape.Build(_vista, phase, haze, sand);
    }

    private void Contact(Transform actor)
    {
        Vector3 position = actor.position;
        position.y = Mathf.Max(position.y + .025f, street.bounds.max.y + .016f);
        Draw(_contact, actor, position);
    }

    private void Draw(Mesh mesh, Transform parent, Vector3 position)
    {
        var go = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.position = position;
        go.transform.SetParent(parent, true);
        go.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = go.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = _details;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
    }

    private void OnDestroy()
    {
        Destroy(_vista);
        Destroy(_contact);
        Destroy(_details);
        Destroy(_sand);
    }
}

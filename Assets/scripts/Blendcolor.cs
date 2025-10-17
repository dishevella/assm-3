using UnityEngine;

public class SkyboxBlender : MonoBehaviour
{
    public Material skyboxMat;
    [Range(0f, 1f)] public float blend = 0f;

    void Update()
    {
        skyboxMat.SetFloat("_Blend", blend);
        RenderSettings.skybox = skyboxMat;
        DynamicGI.UpdateEnvironment(); // 更新全局光照
    }
}


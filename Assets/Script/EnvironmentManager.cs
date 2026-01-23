using UnityEngine;

public class EnvironmentManager : MonoBehaviour
{
    public static EnvironmentManager Instance;
    public Light directionalLight;
    public Color nightColor = new Color(0.1f, 0.1f, 0.3f);
    public float nightIntensity = 0.2f;

    private Color dayColor;
    private float dayIntensity;

    void Awake()
    {
        Instance = this;
        if (directionalLight != null)
        {
            dayColor = directionalLight.color;
            dayIntensity = directionalLight.intensity;
        }
    }

    public void SetNight(bool isNight)
    {
        if (directionalLight == null) return;
        
        directionalLight.color = isNight ? nightColor : dayColor;
        directionalLight.intensity = isNight ? nightIntensity : dayIntensity;
        
        RenderSettings.ambientLight = isNight ? nightColor : dayColor;
    }
}
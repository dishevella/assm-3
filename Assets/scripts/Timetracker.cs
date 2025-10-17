using UnityEngine;

public class WeatherController : MonoBehaviour
{
    public ParticleSystem rainSystem;
    public ParticleSystem snowSystem;

    [Header("Skyboxes")]
    public Material sunnySkybox;
    public Material rainSkybox;
    public Material snowSkybox;
    public Material nightSkybox;
    public Material daySkybox;


    [Header("Fog Colors")]
    public Color sunnyFogColor = new Color(0.8f, 0.9f, 1f);
    public Color rainFogColor = new Color(0.4f, 0.5f, 0.6f);
    public Color snowFogColor = new Color(0.9f, 0.95f, 1f);
    public Color nightFogColor = new Color();
    public Color dayFogColor = new Color(0.8f, 0.9f, 1f);

    [Header("Weather Duration (seconds)")]
    public Vector2 sunnyDuration = new Vector2(20f, 40f);
    public Vector2 rainDuration = new Vector2(15f, 30f);
    public Vector2 snowDuration = new Vector2(10f, 25f);
    public float nightDuration ;
    public float dayDuration ;

    [Header("Sunlight")]
    public Light sunlight;
    public float rotationSpeed = 5f;
    private enum Weather { Sunny, Rain, Snow }
    private Weather currentWeather;
    private float timer;
    private float currentDuration;
    private enum Timeofday { Day, Night }
    private Timeofday currentTime;
    private float timer1;
    private float timeduration;

   
    private float lerpT = 0f;
 

    void Start()
    {
        SetWeather(Weather.Sunny);
        SetTimeofDay(Timeofday.Day);
        timeduration = dayDuration;
        currentDuration = Random.Range(sunnyDuration.x, sunnyDuration.y);

    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= currentDuration)
        {
            Weather nextWeather = GetNextWeather();
            SetWeather(nextWeather);
        }
        timer1 += Time.deltaTime;
        if (timer1 >= timeduration)
        {
            SwitchTimeofDay();
        }
        float cycle = timer1 / (dayDuration + nightDuration);
        sunlight.transform.rotation = Quaternion.Euler(new Vector3(cycle * 360f - 90f,170f, 0f));
        ApplyEnvironmentBlend();
    }
    void Updateskybox()
    {
        if (currentTime == Timeofday.Day)
        {
            if (currentWeather == Weather.Sunny)
                RenderSettings.skybox = daySkybox;
            else if (currentWeather == Weather.Rain)
                RenderSettings.skybox = rainSkybox;
            else if (currentWeather == Weather.Snow)
                RenderSettings.skybox = snowSkybox;
        }
        else
        {
            if (currentWeather == Weather.Sunny)
                RenderSettings.skybox = nightSkybox;
            else if (currentWeather == Weather.Rain)
                RenderSettings.skybox = rainSkybox;
            else if (currentWeather == Weather.Snow)
                RenderSettings.skybox = snowSkybox;
        }
    }
    void UpdateColor()
    {
        if(currentTime == Timeofday.Day)
        {
            if (currentWeather == Weather.Sunny)
                RenderSettings.fogColor = dayFogColor;
            else if (currentWeather == Weather.Rain)
                RenderSettings.fogColor = rainFogColor;
            else if (currentWeather == Weather.Snow)
                RenderSettings.fogColor = snowFogColor;
        }
        else
        {
            if (currentWeather == Weather.Sunny)
                RenderSettings.fogColor = nightFogColor;
            else if (currentWeather == Weather.Rain)
                RenderSettings.fogColor = rainFogColor;
            else if (currentWeather == Weather.Snow)
                RenderSettings.fogColor = snowFogColor;
        }
    }
    void SwitchTimeofDay()
    {
        if (currentTime == Timeofday.Day)
        {
            timer1 = 0f;
            timeduration = nightDuration ;
            currentTime = Timeofday.Night;
            Updateskybox();
            UpdateColor();
            Debug.Log("switch to night");
        }
        else
        {
            timer1 = 0f;
            currentTime = Timeofday.Day;
            timeduration = dayDuration ;
            Updateskybox();
            UpdateColor();
            Debug.Log("Switch to Day");

        }
    }
    Weather GetNextWeather()
    {
        Weather next;
        do
        {
            int rand = Random.Range(0, 3);
            next = (Weather)rand;
        } while (next == currentWeather);

        return next;
    }

    void SetWeather(Weather newWeather)
    {
        currentWeather = newWeather;
        timer = 0f;

        // 关闭所有粒子系统
        rainSystem.Stop();
        snowSystem.Stop();

        // 切换天气
        switch (currentWeather)
        {
            case Weather.Sunny:
                
                currentDuration = Random.Range(sunnyDuration.x, sunnyDuration.y);
                Updateskybox();
                UpdateColor();
               
                break;

            case Weather.Rain:
                currentDuration = Random.Range(rainDuration.x, rainDuration.y);
                rainSystem.Play();
                Updateskybox();
                RenderSettings.fog = true;
                UpdateColor();
                break;

            case Weather.Snow:
                currentDuration = Random.Range(snowDuration.x, snowDuration.y);
                snowSystem.Play();
                Updateskybox();
                RenderSettings.fog = true;
                UpdateColor();
                break;
        }

        Debug.Log("Weather switched to " + currentWeather + ", duration: " + currentDuration);
    }
    void ApplyEnvironmentBlend()
    {
        Color baseFog = Color.Lerp(dayFogColor, nightFogColor, lerpT);
            Color targetFog = baseFog;
        if (currentWeather == Weather.Rain)
            targetFog = Color.Lerp(baseFog, rainFogColor, lerpT);
        else if (currentWeather == Weather.Snow)
            targetFog = Color.Lerp(baseFog, snowFogColor, lerpT);
                RenderSettings.fogColor = targetFog;
        RenderSettings.ambientLight = Color.Lerp(Color.white, Color.gray, lerpT);
    }
        void SetTimeofDay(Timeofday time)
        {
            currentTime = time;
            RenderSettings.ambientLight = (time == Timeofday.Day) ? Color.white : Color.gray;
        }
    
}
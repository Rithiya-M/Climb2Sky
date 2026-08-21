using System.Collections.Generic;
using UnityEngine;

public class RealisticSky : MonoBehaviour
{
    public float dayLength = 120f;
    [Range(0f, 1f)] public float timeOfDay = 0.25f;

    public Color morningColor = new Color(0.45f, 0.70f, 1f);
    public Color dayColor = new Color(0.25f, 0.65f, 0.95f);
    public Color sunsetColor = new Color(0.95f, 0.45f, 0.25f);
    public Color nightColor = new Color(0.05f, 0.08f, 0.18f);

    public SpriteRenderer skyBackground;
    public Transform sun;
    public Transform moon;
    public ParticleSystem stars;
    public List<CloudItem> clouds = new List<CloudItem>();



    [System.Serializable]
    public class CloudItem
    {
        public Transform transform;
        public float speed = 0.12f;
    }

    private Transform cam;
    private Vector3 lastCamPos;

    void Start()
    {
        if (Camera.main != null)
        {
            cam = Camera.main.transform;
            lastCamPos = cam.position;
        }

        if (stars != null)
            stars.Stop();
    }

    void Update()
    {
        timeOfDay += Time.deltaTime / dayLength;

        if (timeOfDay >= 1f)
            timeOfDay = 0f;

        UpdateSky();
        UpdateSunAndMoon();
        UpdateStars();
    }

    void UpdateSky()
    {
        if (skyBackground == null)
            return;

        if (timeOfDay < 0.25f)
            skyBackground.color = Color.Lerp(nightColor, morningColor, timeOfDay / 0.25f);
        else if (timeOfDay < 0.5f)
            skyBackground.color = Color.Lerp(morningColor, dayColor, (timeOfDay - 0.25f) / 0.25f);
        else if (timeOfDay < 0.75f)
            skyBackground.color = Color.Lerp(dayColor, sunsetColor, (timeOfDay - 0.5f) / 0.25f);
        else
            skyBackground.color = Color.Lerp(sunsetColor, nightColor, (timeOfDay - 0.75f) / 0.25f);
    }

    void UpdateSunAndMoon()
    {
        float angle = timeOfDay * Mathf.PI * 2f;

        if (sun != null)
        {
            sun.localPosition = new Vector3(
                Mathf.Sin(angle - Mathf.PI / 2f) * 11f,
                Mathf.Cos(angle - Mathf.PI / 2f) * 7f - 1f,
                2f
            );
        }

        if (moon != null)
        {
            moon.localPosition = new Vector3(
                Mathf.Sin(angle + Mathf.PI / 2f) * 11f,
                Mathf.Cos(angle + Mathf.PI / 2f) * 7f - 1f,
                2f
            );
        }
    }

    void UpdateStars()
    {
        if (stars == null)
            return;

        if (timeOfDay >= 0.55f)
        {
            if (!stars.isPlaying)
                stars.Play();
        }
        else
        {
            if (stars.isPlaying)
                stars.Stop();
        }
    }

    void LateUpdate()
    {
        if (cam == null)
            return;

        Vector3 movement = cam.position - lastCamPos;

        foreach (CloudItem cloud in clouds)
        {
            if (cloud.transform == null)
                continue;

            Vector3 pos = cloud.transform.position;

            pos.x += cloud.speed * Time.deltaTime;
            pos.x -= movement.x * cloud.speed;
            pos.y -= movement.y * cloud.speed;

            if (pos.x > cam.position.x + 14f)
                pos.x = cam.position.x - 14f;

            if (pos.x < cam.position.x - 14f)
                pos.x = cam.position.x + 14f;

            cloud.transform.position = pos;
        }

        lastCamPos = cam.position;
    }
}
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class VideoQualityController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown qualityDropdown;

    [Header("Terrain")]
    public Terrain targetTerrain;

    [Header("Fire Effects")]
    public ParticleSystem[] fireParticles;

    [Header("Quality Levels in Project Settings > Quality")]
    public int lowQualityIndex = 0;
    public int mediumQualityIndex = 1;
    public int highQualityIndex = 2;

    private float originalDetailDistance;
    private float originalDetailDensity;

    private List<float> originalFireRates = new List<float>();
    private List<float> originalFireSizes = new List<float>();

    private const string QualityPrefKey = "VideoQualityLevel";

    private void Start()
    {
        if (targetTerrain != null)
        {
            originalDetailDistance = targetTerrain.detailObjectDistance;
            originalDetailDensity = targetTerrain.detailObjectDensity;
        }

        originalFireRates.Clear();
        originalFireSizes.Clear();

        if (fireParticles != null)
        {
            foreach (ParticleSystem fire in fireParticles)
            {
                if (fire != null)
                {
                    var emission = fire.emission;
                    originalFireRates.Add(emission.rateOverTime.constant);

                    var main = fire.main;
                    originalFireSizes.Add(main.startSize.constant);
                }
                else
                {
                    originalFireRates.Add(0f);
                    originalFireSizes.Add(0f);
                }
            }
        }

        int savedQuality = PlayerPrefs.GetInt(QualityPrefKey, 2); 

        if (qualityDropdown != null)
        {
            qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
            qualityDropdown.value = savedQuality;
            qualityDropdown.RefreshShownValue();
        }

        ApplyQuality(savedQuality);
    }

    public void OnQualityChanged(int index)
    {
        PlayerPrefs.SetInt(QualityPrefKey, index);
        PlayerPrefs.Save();

        ApplyQuality(index);
    }

    private void ApplyQuality(int index)
    {
        switch (index)
        {
            case 0:
                SetLow();
                break;

            case 1:
                SetMedium();
                break;

            case 2:
                SetHigh();
                break;
        }
    }

    private void SetLow()
    {
        QualitySettings.SetQualityLevel(lowQualityIndex, true);

        if (targetTerrain != null)
        {
            targetTerrain.detailObjectDistance = 0f;
            targetTerrain.detailObjectDensity = 0f;
        }
     
        SetAllFireActive(false);
    }

    private void SetMedium()
    {
        QualitySettings.SetQualityLevel(mediumQualityIndex, true);

        if (targetTerrain != null)
        {
            targetTerrain.detailObjectDistance = originalDetailDistance * 0.5f;
            targetTerrain.detailObjectDensity = originalDetailDensity * 0.5f;
        }

        SetAllFireActive(true);
        SetAllFireValues(0.5f, 0.7f);
    }

    private void SetHigh()
    {
        QualitySettings.SetQualityLevel(highQualityIndex, true);

        if (targetTerrain != null)
        {
            targetTerrain.detailObjectDistance = originalDetailDistance;
            targetTerrain.detailObjectDensity = originalDetailDensity;
        }

        SetAllFireActive(true);
        SetAllFireValues(1f, 1f);
    }

    private void SetAllFireActive(bool state)
    {
        if (fireParticles == null) return;

        foreach (ParticleSystem fire in fireParticles)
        {
            if (fire != null)
            {
                fire.gameObject.SetActive(state);
            }
        }
    }

    private void SetAllFireValues(float emissionMultiplier, float sizeMultiplier)
    {
        if (fireParticles == null) return;

        for (int i = 0; i < fireParticles.Length; i++)
        {
            ParticleSystem fire = fireParticles[i];
            if (fire == null) continue;

            if (!fire.gameObject.activeSelf)
                fire.gameObject.SetActive(true);

            var emission = fire.emission;
            emission.rateOverTime = originalFireRates[i] * emissionMultiplier;

            var main = fire.main;
            main.startSize = originalFireSizes[i] * sizeMultiplier;
        }
    }
}
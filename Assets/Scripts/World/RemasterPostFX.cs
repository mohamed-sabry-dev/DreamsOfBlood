using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DreamsOfBlood.World
{
    public static class RemasterPostFX
    {
        public static void EnsurePostProcessing(Transform parent)
        {
            if (Object.FindAnyObjectByType<Volume>() != null) return;

            GameObject go = new GameObject("NoirPostProcessVolume");
            go.transform.SetParent(parent);
            Volume vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 10f;

            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();

            Vignette vig = profile.Add<Vignette>(true);
            vig.color.Override(new Color(0.02f, 0.01f, 0.02f));
            vig.intensity.Override(0.36f);
            vig.smoothness.Override(0.45f);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.85f);
            bloom.intensity.Override(0.45f);

            ColorAdjustments color = profile.Add<ColorAdjustments>(true);
            color.saturation.Override(-24f);
            color.contrast.Override(14f);

            FilmGrain grain = profile.Add<FilmGrain>(true);
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(0.25f);

            vol.sharedProfile = profile;
        }
    }
}

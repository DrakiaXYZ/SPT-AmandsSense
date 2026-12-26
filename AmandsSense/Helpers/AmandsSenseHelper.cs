using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;
using JsonType;
using TMPro;
using UnityEngine;

namespace AmandsSense.Helpers
{
    public class AmandsSenseHelper
    {
        public static string Localized(string id, EStringCase @case)
        {
            return LocalizationExtensions.Localized(id, @case);
        }

        public static string Transliterate(string text)
        {
            return Transliteration.Transliterate(text);
        }

        public static Color ToColor(TaxonomyColor taxonomyColor)
        {
            return TaxonomyColorExtension.ToColor(taxonomyColor);
        }

        public static void PlaySound(Vector3 position, AudioClip clip, float volume)
        {
            float distance = Settings.AudioDistance.Value;
            int rolloff = Settings.AudioRolloff.Value;
            if (distance > rolloff) return;

            // Reading a static field of a game struct does not run its static constructor, without this the defaults could all be 0
            IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayOptions>.NativeClassPtr);
            PlayOptions options = PlayOptions.Default;
            options.volume = volume;
            options.occlusionTest = EOcclusionTest.Fast;

            // Passing a distance skips the game's own range check, and makes the sound priority follow the AudioDistance setting
            Singleton<BetterAudio>.Instance.PlayAtPoint(position, clip, BetterAudio.AudioSourceGroupType.Environment, rolloff, ref options, distance * distance);
        }

        public static bool IsNightVisionActive(Player player)
        {
            NightVisionComponent nvComponent = player.NightVisionObserver.Component;
            if (nvComponent != null && nvComponent.Togglable.On)
            {
                return true;
            }

            return false;
        }

        public static void SetTextOutline(TextMeshPro textMeshPro, float outlineWidth, Color outlineColor)
        {
            Material fontMaterial = textMeshPro.fontMaterial;
            fontMaterial.EnableKeyword("OUTLINE_ON");
            fontMaterial.SetFloat("_OutlineWidth", outlineWidth);
            fontMaterial.SetColor("_OutlineColor", outlineColor);

            textMeshPro.UpdateMeshPadding();
        }
    }
}

using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootstepAudioController : MonoBehaviour
{
    [System.Serializable]
    private class SurfaceFootstepProfile
    {
        public string surfaceTag;
        public AudioClip[] clips;
        [Range(0f, 2f)] public float volumeMultiplier = 1f;
    }

    [SerializeField] private PlayerMovementController movementController;
    [SerializeField] private AudioSource footstepSource;

    [Header("Footstep Sets")]
    [SerializeField] private AudioClip[] defaultFootsteps;
    [SerializeField] private SurfaceFootstepProfile[] surfaceProfiles;

    [Header("Surface Detection")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float raycastDistance = 1.5f;
    [SerializeField] private float raycastStartOffset = 0.2f;

    [Header("Sound")]
    [SerializeField] [Range(0f, 1f)] private float volume = 0.9f;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.08f);

    private void Awake()
    {
        if (footstepSource == null)
        {
            footstepSource = GetComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        if (movementController != null)
        {
            movementController.OnStepTaken += HandleStepTaken;
        }
    }

    private void OnDisable()
    {
        if (movementController != null)
        {
            movementController.OnStepTaken -= HandleStepTaken;
        }
    }

    private void HandleStepTaken()
    {
        if (footstepSource == null)
        {
            return;
        }

        float volumeMultiplier = 1f;
        var clip = SelectFootstepClipForSurface(out volumeMultiplier);
        if (clip == null)
        {
            return;
        }

        footstepSource.pitch = Random.Range(pitchRange.x, pitchRange.y);
        footstepSource.PlayOneShot(clip, volume * volumeMultiplier);
    }

    private AudioClip SelectFootstepClipForSurface(out float volumeMultiplier)
    {
        if (TryGetGroundTag(out var groundTag))
        {
            var profile = FindSurfaceProfileByTag(groundTag);
            if (profile != null)
            {
                volumeMultiplier = profile.volumeMultiplier;
                return PickRandomClip(profile.clips, defaultFootsteps);
            }
        }

        volumeMultiplier = 1f;
        return PickRandomClip(defaultFootsteps);
    }

    private bool TryGetGroundTag(out string tagName)
    {
        tagName = string.Empty;

        var rayStart = transform.position + Vector3.up * raycastStartOffset;
        if (!Physics.Raycast(rayStart, Vector3.down, out var hit, raycastDistance, groundMask, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        if (hit.collider == null)
        {
            return false;
        }

        tagName = hit.collider.tag;
        return !string.IsNullOrWhiteSpace(tagName);
    }

    private SurfaceFootstepProfile FindSurfaceProfileByTag(string tagName)
    {
        if (surfaceProfiles == null || surfaceProfiles.Length == 0)
        {
            return null;
        }

        for (int i = 0; i < surfaceProfiles.Length; i++)
        {
            var profile = surfaceProfiles[i];
            if (profile == null || string.IsNullOrWhiteSpace(profile.surfaceTag))
            {
                continue;
            }

            if (string.Equals(profile.surfaceTag, tagName, System.StringComparison.OrdinalIgnoreCase))
            {
                return profile;
            }
        }

        return null;
    }

    private static AudioClip PickRandomClip(params AudioClip[][] clipSets)
    {
        for (int i = 0; i < clipSets.Length; i++)
        {
            var set = clipSets[i];
            if (set == null || set.Length == 0)
            {
                continue;
            }

            var clip = set[Random.Range(0, set.Length)];
            if (clip != null)
            {
                return clip;
            }
        }

        return null;
    }
}

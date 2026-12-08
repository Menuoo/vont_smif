using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectsMaster : MonoBehaviour
{
    public ParticleSystem[] particles;
    public AudioClip[] clips;

    public static EffectsMaster instance;

    private void Awake()
    {
        instance = this;
    }

    public void PlaySoundAt(int which, Vector3 position)
    {
        AudioSource.PlayClipAtPoint(clips[which], position);
    }

    public void CreateParticleAt(int which, Vector3 position)
    {
        Instantiate(particles[which], position, Quaternion.identity).Play();
    }
}

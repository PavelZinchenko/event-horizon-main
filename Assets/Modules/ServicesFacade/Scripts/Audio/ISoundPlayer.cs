using GameDatabase.Model;
using UnityEngine;

namespace Services.Audio
{
	public interface ISoundPlayer
	{
		float Volume { get; set; }
		void Play(AudioClip audioClip, int soundId = 0, bool loop = false);
        void Play(AudioClipId audioClip, int soundId = 0);

        // volume: 0 to 1, a share of Volume. pan: -1 (left) to 1 (right).
        void Play(AudioClip audioClip, int soundId, bool loop, float volume, float pan);

        // A new volume and pan for a running sound with an ID.
        void SetMix(int soundId, float volume, float pan);
        void Stop(int soundId);
	}

	public class SoundPlayerStub : ISoundPlayer
	{
		public float Volume { get; set; }
		public void Play(AudioClip audioClip, int soundId = 0, bool loop = false) {}
		public void Play(AudioClipId audioClip, int soundId = 0) {}
		public void Play(AudioClip audioClip, int soundId, bool loop, float volume, float pan) {}
		public void SetMix(int soundId, float volume, float pan) {}
		public void Stop(int soundId) {}
	}
}

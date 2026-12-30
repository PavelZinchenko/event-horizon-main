using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using GameDatabase.Model;
using GameServices.Settings;
using Services.Resources;
using Zenject;
using Services.GameApplication;

namespace Services.Audio
{
	public class SoundPlayer : MonoBehaviour, ISoundPlayer
	{
	    [Inject]
	    private void Initialize(
			GameSettings gameSettings, 
			IResourceLocator resourceLocator,
			//SceneBeforeUnloadSignal sceneBeforeUnloadSignal,
			AppActivatedSignal appActivatedSignal)
	    {
            _appActivatedSignal = appActivatedSignal;
            _appActivatedSignal.Event += OnAppActivated;
            _gameSettings = gameSettings;
	        _resourceLocator = resourceLocator;
            Volume = _gameSettings.SoundVolume;
		
			//_sceneBeforeUnloadSignal = sceneBeforeUnloadSignal;
			//_sceneBeforeUnloadSignal.Event += OnSceneBeforeUnload;
		}

		public float Volume
		{
			get
			{
				return _volume;
			}
			set
			{
				_volume = value;
                _gameSettings.SoundVolume = _volume;

				if (_audioSources.Count == 0)
					_audioSources = GetComponents<AudioSource>().Select(item => new AudioSourceData { audioSource = item, id = 0 } ).ToList();

				foreach (var data in _audioSources)
					ApplyVolume(data);
			}
		}

        public void Play(AudioClipId audioClip, int soundId = 0)
        {
            if (Volume <= 0f)
                return;

            Enqueue(new AudioData { AudioClip = _resourceLocator.GetAudioClip(audioClip), Loop = audioClip.Loop, Id = soundId });
        }

        public void Play(AudioClip audioClip, int soundId = 0, bool loop = false) => Play(audioClip, soundId, loop, 1f, 0f);

        public void Play(AudioClip audioClip, int soundId, bool loop, float volume, float pan)
		{
		    if (Volume <= 0f)
		        return;

		    Enqueue(new AudioData { AudioClip = audioClip, Loop = loop, Id = soundId, Volume = volume, Pan = pan });
		}

        public void SetMix(int soundId, float volume, float pan)
        {
            if (soundId != 0)
                Enqueue(new AudioData { Id = soundId, IsMix = true, Volume = volume, Pan = pan });
        }

		public void Stop(int soundId)
		{
			Enqueue(new AudioData { AudioClip = null, Id = soundId });
		}

        public void OnAppActivated(bool active)
        {
            foreach (var data in _audioSources)
                if (active)
                    data.audioSource.UnPause();
	            else
		            data.audioSource.Pause();
		}

		private void OnSceneBeforeUnload()
		{
			foreach (var item in _audioSources)
				item.audioSource.Stop();

			while (Dequeue() != null);
		}

		private AudioSourceData FindAudioSource(int audioClipId)
		{
			foreach (var item in _audioSources)
				if (item.id == audioClipId) return item;

			return null;
		}

		private void StopImmediately(int id)
		{
			var audioSource = FindAudioSource(id);
			if (audioSource != null)
			{
				audioSource.id = 0;
				audioSource.audioSource.Stop();
				return;
			}

			lock (_lockObject)
			{
				foreach (var item in _objects)
					if (item.Id == id)
						item.AudioClip = null;
			}
		}

		private bool IsPlaying(int id)
		{
			var audioSource = FindAudioSource(id);
			return audioSource != null && audioSource.audioSource.isPlaying;
		}

		private void Update()
		{
			AudioData data;
			while ((data = Dequeue()) != null)
			{
				if (data.IsMix)
				{
					SetMix(data);
					continue;
				}

				if (data.AudioClip == null)
				{
					// No ID: a clip that the resource locator did not find.
					if (data.Id != 0)
						StopImmediately(data.Id);
					continue;
				}

				if (data.AudioClip.loadState == AudioDataLoadState.Loading)
				{
                    _loadingObjects.Add(data);
					continue;
				}

				// A sound that replaces its own playing copy adds no copy, so it is never dropped; neither is a loop.
				var own = data.Id != 0 ? FindAudioSource(data.Id) : null;
				var replaces = own != null && own.audioSource.isPlaying && own.audioSource.clip == data.AudioClip;
				var copies = CountCopies(data.AudioClip, replaces ? own : null);
				var time = Time.unscaledTime;
				if (!replaces && !data.Loop && TooMany(data.AudioClip, copies, time))
					continue;

				var audioSource = own ?? GetAudioSource();
	            if (audioSource == null)
	                continue;

				audioSource.audioSource.clip = data.AudioClip;
				audioSource.audioSource.loop = data.Loop;
				audioSource.audioSource.panStereo = data.Pan;
				audioSource.volume = data.Volume;
				audioSource.share = 1f / Mathf.Sqrt(copies + 1);
				ApplyVolume(audioSource);
				audioSource.audioSource.Play();
				audioSource.id = data.Id;
				_lastStarts[data.AudioClip] = time;
	        }

		    _timeFromLastLoadAttempt += Time.unscaledDeltaTime;
		    if (_timeFromLastLoadAttempt > 0.2f)
		    {
		        _timeFromLastLoadAttempt = 0.0f;

                lock (_lockObject)
                {
                    foreach (var item in _loadingObjects)
                    {
                        if (++item.LoadAttempts < 10)
                            _objects.Enqueue(item);
                    }
                }

                _loadingObjects.Clear();
            }
        }

        // A new volume and pan for a running sound, or for one that waits for its clip to load.
        private void SetMix(AudioData data)
        {
            var audioSource = FindAudioSource(data.Id);
            if (audioSource != null)
            {
                audioSource.volume = data.Volume;
                audioSource.audioSource.panStereo = data.Pan;
                ApplyVolume(audioSource);
                return;
            }

            foreach (var item in _loadingObjects)
            {
                if (item.Id != data.Id) continue;
                item.Volume = data.Volume;
                item.Pan = data.Pan;
            }
        }

        private void ApplyVolume(AudioSourceData data) => data.audioSource.volume = _volume * data.volume * data.share;

        // The playing copies of the clip, but the given source.
        private int CountCopies(AudioClip audioClip, AudioSourceData except)
        {
            var count = 0;
            foreach (var data in _audioSources)
                if (data != except && data.audioSource.isPlaying && data.audioSource.clip == audioClip)
                    ++count;

            return count;
        }

        // A swarm of drones with one weapon would keep every voice on one clip at full volume.
        private bool TooMany(AudioClip audioClip, int copies, float time) =>
            copies >= MaxCopies || _lastStarts.TryGetValue(audioClip, out var last) && time - last < MinCopyInterval;

		private AudioSourceData GetAudioSource()
		{
			var audioSource = _audioSources.FirstOrDefault(item => !item.audioSource.isPlaying);
			if (audioSource == null)
			{
				var min = int.MaxValue;
				foreach (var item in _audioSources)
				{
					if (item.audioSource.loop)
						continue;

					var value = item.audioSource.clip.samples - item.audioSource.timeSamples;
					if (value < min)
					{
						audioSource = item;
						min = value;
					}
				}
			}

			return audioSource;
		}

		private void Enqueue(AudioData data)
		{
			lock (_lockObject)
			{
			    if (data.AudioClip != null)
			    {
                    if (TotalClipsInQueue(data.AudioClip) > 2)
                        return;

			        AddClipToQueue(data.AudioClip);
			    }

			    _objects.Enqueue(data);
			}
		}
		
		private AudioData Dequeue()
		{
			lock (_lockObject)
			{
                var data = _objects.Count > 0 ? _objects.Dequeue() : null;

                if (data != null && data.AudioClip != null)
                    RemoveClipFromQueue(data.AudioClip);

			    return data;
			}
		}

	    private int TotalClipsInQueue(AudioClip audioClip)
	    {
	        int value;
	        return _audioClips.TryGetValue(audioClip, out value) ? value : 0;
	    }

        private void AddClipToQueue(AudioClip audioClip)
        {
            int value;
            if (!_audioClips.TryGetValue(audioClip, out value))
                value = 0;
            _audioClips[audioClip] = value + 1;
        }

        private void RemoveClipFromQueue(AudioClip audioClip)
        {
            int value;
            if (!_audioClips.TryGetValue(audioClip, out value))
                return;

            if (value > 1)
                _audioClips[audioClip] = value - 1;
            else
                _audioClips.Remove(audioClip);
        }

        private float _timeFromLastLoadAttempt;
		private float _volume;
		private List<AudioSourceData> _audioSources = new List<AudioSourceData>();
		private Queue<AudioData> _objects = new Queue<AudioData>();
	    private List<AudioData> _loadingObjects = new List<AudioData>();

        private object _lockObject = new object();

        // At most this many copies of one clip play at once, and a new copy waits this long after the last one; a loop
        // and a sound that replaces its own playing copy are exempt. Each new copy plays at 1 / sqrt(copies).
        private const int MaxCopies = 3;
        private const float MinCopyInterval = 0.06f;

		private class AudioData
		{
			public AudioClip AudioClip;
			public bool Loop;
			public int Id;
		    public int LoadAttempts;
			public float Volume = 1f;
			public float Pan;
			// A new volume and pan for the running sound Id.
			public bool IsMix;
		}

		private class AudioSourceData
		{
			public AudioSource audioSource;
			public int id;
			// The sound's own volume, and its share among the copies of its clip.
			public float volume = 1f;
			public float share = 1f;
		}

		//private SceneBeforeUnloadSignal _sceneBeforeUnloadSignal;
		private AppActivatedSignal _appActivatedSignal;
		private GameSettings _gameSettings;
	    private IResourceLocator _resourceLocator;
	    private Dictionary<AudioClip, int> _audioClips = new Dictionary<AudioClip, int>();
	    private Dictionary<AudioClip, float> _lastStarts = new Dictionary<AudioClip, float>();
	}
}

using System;
using System.Collections.Concurrent;
using UnityEngine;

namespace FFmpegUnityBind2.Internal
{
    class EventDispatcher : MonoBehaviour
    {
        // Events are enqueued from FFmpeg's stdout/stderr reader threads as well
        // as the process completion thread, so the queue must be thread-safe.
        static readonly ConcurrentQueue<Event> events = new ConcurrentQueue<Event>();

        public static void Invoke(Event @event)
        {
            events.Enqueue(@event);
        }

        static void TryExecute()
        {
            while (events.TryDequeue(out Event @event))
            {
                try
                {
                    @event?.Handle();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        void Update()
        {
            TryExecute();
        }

        void OnDestroy()
        {
            TryExecute();
        }
    }
}

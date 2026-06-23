//For signage os

import React, { useEffect, useState, useRef, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { fetchServingQueueApi, fetchMissedQueueApi, fetchMarqueeApi } from '../../api/displayApi';
import { DisplayQueueItem } from '../../types/Queue';
import { useDisplaySignalR } from '../../context/SignalRContextDisplay';
import { flashAndSound, initDoorbellAudio } from './utils/queueNotification';
import { getJwtToken, isDisplayAuthenticated, clearDisplayConfig, saveDisplayConfig, getGuidFromToken } from './utils/displayStorage';
import { generateJwtTokenApi } from '../../api/displayApi';
import { useSearchParams } from 'react-router-dom';
import { CurrentMediaResponse, VideoManager } from '../webOSNative/VideoManager';
import { config } from '../../config';
import { axiosInstanceDisplay } from '../../api/axiosInstance';
import { useQuery } from '@tanstack/react-query';

// Clock component
const ClockDisplay: React.FC<{ className?: string }> = ({ className }) => {
  const [currentTime, setCurrentTime] = useState(new Date());

  useEffect(() => {
    const timer = setInterval(() => setCurrentTime(new Date()), 6000);
    return () => clearInterval(timer);
  }, []);

  return (
    <div className={className}>
      <p className="text-3xl">{currentTime.toLocaleDateString('en-US', { weekday: 'short', month: 'short', day: 'numeric' })}</p>
      <p className="text-6xl font-bold">{currentTime.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: true })}</p>
    </div>
  );
};

// Welcome screen
const WelcomeClockDisplay: React.FC = () => {
  const [currentTime, setCurrentTime] = useState(new Date());

  useEffect(() => {
    const timer = setInterval(() => setCurrentTime(new Date()), 6000);
    return () => clearInterval(timer);
  }, []);

  return (
    <div className="text-white text-3xl mt-4 font-semibold text-center">
      <p>{currentTime.toLocaleDateString('en-US', { weekday: 'short', month: 'short', day: 'numeric' })}</p>
      <p className="text-6xl font-bold mt-2">{currentTime.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: true })}</p>
    </div>
  );
};

const LocalVideoPlayer: React.FC<{
  localVideoPath: string;
  onError: () => void;
}> = React.memo(({ localVideoPath, onError }) => {
  const videoRef = useRef<HTMLVideoElement>(null);
  const [isReady, setIsReady] = useState(false);
  const loadedPathRef = useRef<string>('');

  useEffect(() => {
    const video = videoRef.current;
    if (!video || !localVideoPath) return;

    if (loadedPathRef.current === localVideoPath) {
      console.log('[LocalVideo] Source already loaded, skipping');
      return;
    }

    console.log('[LocalVideo] Loading new video:', localVideoPath);
    setIsReady(false);

    const handleCanPlay = () => {
      console.log('[LocalVideo] playing');
      setIsReady(true);
      loadedPathRef.current = localVideoPath;

      // Play with sound (no muted needed for webOS Signage)
      video.play().catch((err) => {
        console.error('[LocalVideo] Play failed:', err);
        if (!err.message?.includes('interrupted')) {
          onError();
        }
      });
    };

    const handleError = (e: Event) => {
      console.error('[LocalVideo] Video error:', e);
      const video = videoRef.current;
      if (video?.error) {
        console.error('[LocalVideo] Error details:', {
          code: video.error.code,
          message: video.error.message,
          currentSrc: video.currentSrc,
          src: video.src,
        });
      }
      onError();
    };

    video.addEventListener('canplay', handleCanPlay);
    video.addEventListener('error', handleError);

    video.src = localVideoPath;
    video.load();

    return () => {
      video.removeEventListener('canplay', handleCanPlay);
      video.removeEventListener('error', handleError);
      video.pause();
    };
  }, [localVideoPath, onError]);

  return (
    <div className="video-aspect bg-black flex items-center justify-center max-h-[70vh]" >
      <video
        ref={videoRef}
        autoPlay
        loop
        playsInline
        // NO muted - webOS Signage supports AAC audio
        className="w-full h-full"
        style={{ opacity: isReady ? 1 : 0 }}
      />
      {!isReady && (
        <div className="absolute inset-0 flex items-center justify-center text-white text-2xl">
          Loading video...
        </div>
      )}
      <ClockDisplay className="absolute top-4 right-4 bg-black bg-opacity-60 text-white p-3 rounded-lg" />
    </div>
  );
}, (prevProps, nextProps) => {
  return prevProps.localVideoPath === nextProps.localVideoPath;
});
LocalVideoPlayer.displayName = 'LocalVideoPlayer';

// Default welcome screen
const DefaultWelcomeScreen: React.FC = React.memo(() => (
  <div className='h-full max-h-[70vh]' >
    <div className="h-full flex flex-col font-sans overflow-hidden inset-0 items-center justify-center bg-primary">
      <div className="absolute inset-0 opacity-30 flex justify-end">
        <div className="h-full max-h-[70vh] w-3/4 bg-gradient-to-r from-transparent via-white to-transparent transform rotate-12" ></div>
      </div>
      <div className="relative z-10 text-center">
        <div className="mb-8">
          <h1 className="text-8xl font-bold text-white drop-shadow-2xl transform">Welcome!</h1>
          <WelcomeClockDisplay />
        </div>
        <div className="flex justify-center space-x-4 mt-8">
          <div className="w-4 h-4 bg-white rounded-full animate-bounce"></div>
          <div className="w-4 h-4 bg-white rounded-full animate-bounce" style={{ animationDelay: '0.1s' }}></div>
          <div className="w-4 h-4 bg-white rounded-full animate-bounce" style={{ animationDelay: '0.2s' }}></div>
        </div>
      </div>
    </div>
  </div>
));
DefaultWelcomeScreen.displayName = 'DefaultWelcomeScreen';

const ImagesPlayer: React.FC<{ updateTick: number }> = React.memo(({ updateTick }) => {
  const displayGuid = getGuidFromToken();
  const [currentIndex, setCurrentIndex] = useState(0);
  const [visible, setVisible] = useState(true);

  const { data, isPending, error } = useQuery({
    queryKey: ['currentDisplayMedia', displayGuid, updateTick], 
    queryFn: async () => {
      const res = await axiosInstanceDisplay.get<CurrentMediaResponse>(
        `/GetCurrentDisplayMedia/${displayGuid}`,
      );
      return res.data;
    },
    enabled: !!displayGuid,
  });

  useEffect(() => {
  const mediaList = data?.mediaList;
  if (!mediaList || mediaList.length <= 1) return;

  const interval = setInterval(() => {
    setVisible(false);

    setTimeout(() => {
      setCurrentIndex(prev => (prev + 1) % mediaList.length);
      requestAnimationFrame(() => {
        requestAnimationFrame(() => {
          setVisible(true);
        });
      });
    }, 1000);

  }, 6000);

  return () => clearInterval(interval);
}, [data?.mediaList]);

  if (isPending) return <div>Loading...</div>;
  if (error) return <div>Failed to load images</div>;

  const mediaList = data?.mediaList ?? [];
  const current = mediaList[currentIndex];

  return (
    <div className="h-full max-h-[70vh] flex justify-center relative">
      <img
        key={current?.guid}
        src={`${config.apiUrl}/api/Media/Media/${current?.guid}`}
        alt={current?.filename}
        className="h-full w-auto"
        style={{
          opacity: visible ? 1 : 0,
          transition: 'opacity 1s ease-in-out', //must match transition duration above
        }}
      />
      <ClockDisplay className="absolute top-4 right-4 bg-black bg-opacity-60 text-white p-3 rounded-lg" />
    </div>
  );
});

ImagesPlayer.displayName = 'ImagesPlayer';

const VideoPlayer: React.FC<{ updateTick: number }> = React.memo(({ updateTick }) => {
  const displayGuid = getGuidFromToken();
  const [currentIndex, setCurrentIndex] = useState(0);
  const [visible, setVisible] = useState(true);

  const { data, isPending, error } = useQuery({
    queryKey: ['currentDisplayMedia', displayGuid, updateTick], 
    queryFn: async () => {
      const res = await axiosInstanceDisplay.get<CurrentMediaResponse>(
        `/GetCurrentDisplayMedia/${displayGuid}`,
      );
      return res.data;
    },
    enabled: !!displayGuid,
  });

  useEffect(() => {
  const mediaList = data?.mediaList;
  if (!mediaList || mediaList.length <= 1) return;

  const interval = setInterval(() => {
    setVisible(false);

    setTimeout(() => {
      setCurrentIndex(prev => (prev + 1) % mediaList.length);
      requestAnimationFrame(() => {
        requestAnimationFrame(() => {
          setVisible(true);
        });
      });
    }, 1000);

  }, 6000);

  return () => clearInterval(interval);
  }, [data?.mediaList]);

  if (isPending) return <div>Loading...</div>;
  if (error) return <div>Failed to load images</div>;

  const mediaList = data?.mediaList ?? [];
  const current = mediaList[0];

  return (
    <div className="video-aspect bg-white flex items-center justify-center max-h-[70vh]" >
      <video
        src={`${config.apiUrl}/api/Media/Media/${current?.guid}`}
        autoPlay
        loop
        playsInline
        // NO muted - webOS Signage supports AAC audio
        className="w-full h-full"
      />
      <ClockDisplay className="absolute top-4 right-4 bg-black bg-opacity-60 text-white p-3 rounded-lg" />
    </div>
  );
});

VideoPlayer.displayName = 'VideoPlayer';

const DisplayWithVideo: React.FC = () => {
  const navigate = useNavigate();
  const [missQueuePage, setMissQueuePage] = useState(0);
  const [flash, setFlash] = useState<string[]>([]);
  const [servingQueue, setServingQueue] = useState<DisplayQueueItem[]>([]);
  const [missedQueue, setMissedQueue] = useState<DisplayQueueItem[]>([]);
  const [_loading, setLoading] = useState(true);
  const [marqueeText, setMarqueeText] = useState("Loading...");

  // NEW VIDEO STATE - now stores local file path
  const [localVideoPath, setLocalVideoPath] = useState<string>("");
  const [isVideoEnabled, setIsVideoEnabled] = useState(false);
  const [isImage, setIsImage] = useState(false);
  const [mediaUpdateTick, setMediaUpdateTick] = useState(0);
  // mediaKey forces full unmount+remount of the active player on media update
  const [mediaKey, setMediaKey] = useState(0);
  const videoManagerRef = useRef<VideoManager | null>(null);

  const { displayHub, reconnectTick, isConnected } = useDisplaySignalR();
  const [checkingAuth, setCheckingAuth] = useState(true);
  const [searchParams] = useSearchParams();
  const code = searchParams.get('code');
  const guid = getGuidFromToken();

  useEffect(() => {
    initDoorbellAudio();
  }, []);

  useEffect(() => {
    const authenticate = async () => {
      clearDisplayConfig();
      if (isDisplayAuthenticated()) {
        setCheckingAuth(false);
        return;
      }

      if (code) {
        const token = await generateJwtTokenApi(code);
        saveDisplayConfig(token);
        setCheckingAuth(false);
        return;
      }
      navigate('/DisplayHome', { replace: true });
    };

    authenticate();
  }, [searchParams, navigate]);

  const loadQueues = async () => {
    try {
      const jwt = getJwtToken();
    
      if (!jwt) throw new Error('No token');

      const [serving, missed] = await Promise.all([
        fetchServingQueueApi(jwt),
        fetchMissedQueueApi(jwt),
      ]);

      setServingQueue(serving);
      setMissedQueue(missed);

      return { serving, missed };

    } catch {
      //clearDisplayConfig();
      //navigate('/DisplayHome', { replace: true });
      return { serving: [], missed: [] };

    } finally {
      setLoading(false);
    }
  };

  const loadMarquee = async () => {
    try {
      const jwt = getJwtToken();
      if (!jwt) throw new Error('No token');

      const [marquee] = await Promise.all([
        fetchMarqueeApi(jwt)
      ]);

      setMarqueeText(marquee);
    } catch {
      setMarqueeText("Failed to load text...");
    }
  };

  const checkIsImage = async () => {
    try {
      const displayGuid = getGuidFromToken();

      const res = await axiosInstanceDisplay.get<CurrentMediaResponse>(
        `/GetCurrentDisplayMedia/${displayGuid}`
      );

      if (res.data.isImages) {
        setIsImage(true);
      } else {
        setIsImage(false);
      }
    } catch (error) {
      console.error('Check image error', error);
    }
  };

  useEffect(() => {
    if (checkingAuth || !isConnected) return;
    loadQueues();
    loadMarquee();
    checkIsImage();
  }, [checkingAuth, isConnected, reconnectTick]);

  // NEW VIDEO INITIALIZATION - uses VideoManager
  useEffect(() => {
    const initializeVideo = async () => {
      const manager = new VideoManager(
        guid,
        (localPath) => {
          console.log('[DisplayTv] Video ready:', localPath);
          setLocalVideoPath(localPath);
          setIsVideoEnabled(true);
        },
        () => {
          console.log('[DisplayTv] No video available');
          setLocalVideoPath("");
          setIsVideoEnabled(false);
        },
        (err) => {
          console.error('[DisplayTv] Video error:', err);
          setIsVideoEnabled(false);
        }
      );

      videoManagerRef.current = manager;
      await manager.initialize();
    };

    initializeVideo();
  }, []);

  const initializeMedia = useCallback(async () => {
    console.log(`called`)
    try {
      const displayGuid = getGuidFromToken();
      const res = await axiosInstanceDisplay.get<CurrentMediaResponse>(
        `/GetCurrentDisplayMedia/${displayGuid}`
      );

      if (res.data.isImages) {
        console.log('[initializeMedia] Switching to image mode');
        setIsImage(true);
        setIsVideoEnabled(false);
        setLocalVideoPath("");
        setMediaUpdateTick(prev => prev + 1);
        setMediaKey(prev => prev + 1); 
      } else {
        console.log('[initializeMedia] Switching to video mode');
        setIsImage(false);
        setMediaKey(prev => prev + 1);
        if (videoManagerRef.current) {
          await videoManagerRef.current.handleVideoUpdate();
        }
      }
    } catch (error) {
      console.error('[initializeMedia] error:', error);
    }
  }, []);

  useEffect(() => {
    if (!missedQueue || missedQueue.length <= 6) return;
    const interval = setInterval(() => {
      setMissQueuePage(prev => (prev + 1) % Math.ceil(missedQueue.length / 6));
    }, 10000);
    return () => clearInterval(interval);
  }, [missedQueue]);

  const startIndex = missQueuePage * 6;
  const visibleMissQueues = missedQueue.slice(startIndex, startIndex + 6);

  // SignalR handlers
  useEffect(() => {
    if (!displayHub) return;

    const handlers = {
      QueueCreated: (_q: string) => loadQueues(),

      QueueStatusChanged: async (q: string) => {
        const { serving } = await loadQueues();
        if (serving.some(item => String(item.queueNumber) === q)) {
          flashAndSound(q, setFlash);
        }
      },

      QueueRecalled: async (q: string) => {
        const { serving } = await loadQueues();
        if (serving.some(item => String(item.queueNumber) === q)) {
          flashAndSound(q, setFlash);
        }
      },
      QueueMissed: loadQueues,
      QueueEnded: loadQueues,
      QueueTransferred: loadQueues,
      QueuesArchived: loadQueues,
      QueueStored: loadQueues,

      DisplayMediaUpdated: async () => {
        console.log('[SignalR] DisplayMediaUpdated — reinitializing media');
        await initializeMedia();
      },
    };

    Object.entries(handlers).forEach(([event, handler]) => displayHub.on(event, handler));

    return () => {
      Object.entries(handlers).forEach(([event, handler]) => displayHub.off(event, handler));
    };
  }, [displayHub, initializeMedia]);

  if (checkingAuth) {
    return (
      <div className="h-screen flex items-center justify-center text-white text-2xl bg-gray-900">
        Connecting display…
      </div>
    );
  }

  return (
    <div className="h-screen w-screen bg-white flex flex-col font-sans overflow-hidden fixed inset-0">
      <div className="flex-1 flex overflow-hidden">

        {/* Serving Queue */}
        <div className="w-2/6 shrink-0 bg-white flex flex-col overflow-hidden">
        <div className="w-full flex py-4 bg-primary justify-center">
            <img src="/images/logo.svg" className="px-8 p-2 mb-4" alt="Logo" />
          </div>
          <div className="max-w-4xl grid grid-cols-[3fr_2fr] items-center text-5xl font-bold bg-white mb-1 text-center pt-4">
            <div>NOW SERVING</div>
            <div className="text-5xl">COUNTER</div>
          </div>
          <div className="flex-1 space-y-4 overflow-y-auto2">
            {servingQueue.map(item => (
              <div
                key={item.queueNumber}
                className="rounded-lg grid grid-cols-[3fr_2fr] items-center relative overflow-hidden text-center pt-2"
              >
                {/* Flashing background layer - separate from content */}
                <div
                  className={`absolute inset-0 rounded-lg transition-all duration-500
                    ${flash.includes(String(item.queueNumber))
                      ? 'animate-pulse shadow-lg shadow-white'
                      : ''
                    }`}
                  style={{
                    backgroundColor: flash.includes(String(item.queueNumber)) ? '#FF6' : '#FFFFFF'
                  }}
                />

                {/* Content layer - no transitions */}
                <span className="text-8xl font-bold text-black relative z-10">
                  {item.queueNumber}
                </span>
                <span className="text-8xl font-bold text-black relative z-10">
                  {item.servicePointName}
                </span>
              </div>
            ))}
          </div>
        </div>

        {/* Video / Welcome + Missed */}
        <div className="w-full flex flex-col overflow-hidden border-theme">
          {/* mediaKey forces full unmount+remount whenever DisplayMediaUpdated fires */}
          {isImage ? (
            <ImagesPlayer key={mediaKey} updateTick={mediaUpdateTick} />
          ) : (
            <VideoPlayer key={mediaKey} updateTick={mediaUpdateTick} />
            // <LocalVideoPlayer
            //   key={mediaKey}
            //   localVideoPath={localVideoPath}
            //   onError={() => setIsVideoEnabled(false)}
            // />
          // ) : (
          //   <DefaultWelcomeScreen key={mediaKey} />
          // 
          )}

          {/* Missed Queue */}
          <div className="flex-1 bg-white p-4 border-t-4 border-theme">
            <h2 className="text-3xl font-bold text-red-600 mb-2 text-center">MISSED QUEUE</h2>
            <div className="grid grid-cols-3 gap-3">
              {visibleMissQueues.map(item => (
                <div key={item.queueNumber} className={`bg-red-50 border-2 border-red-200 rounded-lg py-1 text-center`}>
                  <span className="text-6xl font-bold text-red-600">{item.queueNumber}</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      </div>

      {/* Bottom Marquee */}
      <div className="fixed bottom-0 w-full text-white overflow-hidden h-20 flex items-center bg-primary">
        <div className="marquee text-5xl font-bold">{marqueeText}&nbsp;&nbsp;&nbsp;</div>
      </div>
    </div>
  );
};

export default DisplayWithVideo;
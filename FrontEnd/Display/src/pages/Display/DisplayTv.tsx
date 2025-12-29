import React, { useEffect, useState, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { fetchServingQueueApi, fetchMissedQueueApi, fetchMarqueeApi } from '../../api/displayApi';
import { DisplayQueueItem } from '../../types/Queue';
import { useDisplaySignalR } from '../../context/SignalRContextDisplay';
import { axiosInstanceDisplay } from '../../api/axiosInstance';
import { flashAndSound } from './utils/queueNotification';
import { getJwtToken, isDisplayAuthenticated, clearDisplayConfig, saveDisplayConfig } from './utils/displayStorage';
import { generateJwtTokenApi } from '../../api/displayApi';
import { useSearchParams } from 'react-router-dom';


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

// Welcome screen <clock></clock>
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

// Video playlist player with preloading
const VideoPlaylistPlayer: React.FC<{ playlist: string[]; onError: () => void; }> = React.memo(({ playlist, onError }) => {
  const [currentIndex, setCurrentIndex] = useState(0);
  const videoRef = useRef<HTMLVideoElement>(null);
  const preloadRefs = useRef<Map<string, HTMLVideoElement>>(new Map());

  const currentVideoUrl = playlist[currentIndex] || null;
  const isSingleVideo = playlist.length === 1;

  useEffect(() => {
    if (isSingleVideo) return;

    preloadRefs.current.clear();
    playlist.forEach((url) => {
      const video = document.createElement('video');
      video.src = url;
      video.preload = 'auto';
      video.muted = true;
      preloadRefs.current.set(url, video);
      video.load();
    });

    return () => {
      preloadRefs.current.forEach(video => {
        video.src = '';
        video.load();
      });
      preloadRefs.current.clear();
    };
  }, [playlist, isSingleVideo]);

  const handleVideoEnded = () => {
    if (!isSingleVideo) setCurrentIndex((prev) => (prev + 1) % playlist.length);
  };

  const handleVideoError = () => {
    console.error('[Playlist] Video failed');
    onError();
  };

  useEffect(() => {
    if (!isSingleVideo && videoRef.current && currentVideoUrl) {
      videoRef.current.src = currentVideoUrl;
      videoRef.current.load();
      videoRef.current.play().catch(console.error);
    }
  }, [currentIndex, currentVideoUrl, isSingleVideo]);

  return (
    <div className="flex-1 relative bg-black flex items-center justify-center">
      <video
        ref={videoRef}
        autoPlay
        loop={isSingleVideo}
        muted
        playsInline
        className="w-full h-full object-cover"
        onEnded={handleVideoEnded}
        onError={handleVideoError}
      />
      <ClockDisplay className="absolute top-4 right-4 bg-black bg-opacity-60 text-white p-3 rounded-lg" />
      {playlist.length > 1 && (
        <div className="absolute bottom-4 right-4 bg-black bg-opacity-70 text-white px-3 py-2 rounded text-xl">
          {currentIndex + 1} / {playlist.length}
        </div>
      )}
    </div>
  );
});
VideoPlaylistPlayer.displayName = 'VideoPlaylistPlayer';

// Default welcome screen
const DefaultWelcomeScreen: React.FC = React.memo(() => (
  <div className="flex-1 relative bg-gray-900 flex flex-col font-sans overflow-hidden inset-0 items-center justify-center">
    <div className="absolute inset-0 opacity-30">
      <div className="w-full h-full bg-gradient-to-r from-transparent via-white to-transparent transform rotate-12"></div>
    </div>
    <div className="relative z-10 text-center">
      <div className="mb-8">
        <h1 className="text-8xl font-bold text-white drop-shadow-2xl transform rotate-3">Welcome!</h1>
        <WelcomeClockDisplay />
      </div>
      <div className="flex justify-center space-x-4 mt-8">
        <div className="w-4 h-4 bg-white rounded-full animate-bounce"></div>
        <div className="w-4 h-4 bg-white rounded-full animate-bounce" style={{ animationDelay: '0.1s' }}></div>
        <div className="w-4 h-4 bg-white rounded-full animate-bounce" style={{ animationDelay: '0.2s' }}></div>
      </div>
    </div>
  </div>
));
DefaultWelcomeScreen.displayName = 'DefaultWelcomeScreen';

const DisplayTv: React.FC = () => {
  const navigate = useNavigate();
  const [missQueuePage, setMissQueuePage] = useState(0);
  const [marqueeText, setMarqueeText] = useState("Loading...");
  const [flash, setFlash] = useState<string[]>([]);
  const [servingQueue, setServingQueue] = useState<DisplayQueueItem[]>([]);
  const [missedQueue, setMissedQueue] = useState<DisplayQueueItem[]>([]);
  const [_loading, setLoading] = useState(true);
  const [videoPlaylist, setVideoPlaylist] = useState<string[]>([]);
  const [isVideoEnabled, setIsVideoEnabled] = useState(false);
  const { displayHub } = useDisplaySignalR();
  const [checkingAuth, setCheckingAuth] = useState(true);
   const [searchParams] = useSearchParams();
  const code = searchParams.get('code');
  const [paramsReady, setParamsReady] = useState(false);

 useEffect(() => {
  setParamsReady(true);
}, []);

useEffect(() => {
  if (!paramsReady) return; 

  const authenticate = async () => {
    if (isDisplayAuthenticated()) {
      setCheckingAuth(false);
      return;
    }

    if (code) {
      try {
        const token = await generateJwtTokenApi(code);
        saveDisplayConfig(token);
        setCheckingAuth(false);
        return;
      } catch {
        // fall through
      }
    }

    clearDisplayConfig();
    navigate('/DisplayHome', { replace: true });
  };

  authenticate();
}, [paramsReady, code, navigate]);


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
    } catch {
      clearDisplayConfig();
      navigate('/DisplayHome', { replace: true });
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

  useEffect(() => {
    if (!checkingAuth) {
      loadQueues();
    }
  }, [checkingAuth]);

  useEffect(() => {
    if (!checkingAuth) {
      loadMarquee();
    }
  }, [checkingAuth]);


  useEffect(() => {
    const fetchInitialPlaylist = async () => {
      try {
        const res = await axiosInstanceDisplay.get<{
          success: boolean;
          hasVideo: boolean;
          playlistUrls?: string[];
          fullUrl?: string;
        }>('/GetCurrentVideo');

        const playlist = res.data.playlistUrls?.length
          ? res.data.playlistUrls
          : res.data.fullUrl
          ? [res.data.fullUrl]
          : [];

        setVideoPlaylist(playlist);
        setIsVideoEnabled(playlist.length > 0);
      } catch {
        setIsVideoEnabled(false);
      }
    };
    fetchInitialPlaylist();
  }, []);

  useEffect(() => {
    if (!missedQueue || missedQueue.length <= 9) return;
    const interval = setInterval(() => {
      setMissQueuePage(prev => (prev + 1) % Math.ceil(missedQueue.length / 9));
    }, 5000);
    return () => clearInterval(interval);
  }, [missedQueue]);

  const startIndex = missQueuePage * 9;
  const visibleMissQueues = missedQueue.slice(startIndex, startIndex + 9);

  useEffect(() => {
    if (!displayHub) return;

    const handlers = {
      QueueCreated: (_q: string) => loadQueues(),
      QueueStatusChanged: (q: string) => { loadQueues(); flashAndSound(q, setFlash); },
      QueueRecalled: (q: string) => { loadQueues(); flashAndSound(q, setFlash); },
      QueueMissed: loadQueues,
      QueueEnded: loadQueues,
      QueueTransferred: loadQueues,
      VideosUpdated: (urls: string[]) => {
        setVideoPlaylist(urls.length > 0 ? urls : []);
        setIsVideoEnabled(urls.length > 0);
      },
    };

    Object.entries(handlers).forEach(([event, handler]) => displayHub.on(event, handler));

    return () => {
      Object.entries(handlers).forEach(([event, handler]) => displayHub.off(event, handler));
    };
  }, [displayHub]);

 if (checkingAuth) {
  return (
    <div className="h-screen flex items-center justify-center text-white text-2xl bg-gray-900">
      Connecting display…
    </div>
  );
}
  return (
    <div className="h-screen w-screen bg-gray-900 flex flex-col font-sans overflow-hidden fixed inset-0">
      <div className="flex-1 flex overflow-hidden">
        
        {/* Serving Queue */}
        <div className="w-1/2 bg-white p-6 flex flex-col overflow-hidden">
            <img
        src="/images/singlife.png"
        className="max-w-[300px] mb-5"
        alt="Logo"
      />
      <div className="max-w-4xl grid grid-cols-[2fr_1fr] items-center text-5xl font-bold bg-white py-1 mb-1">
        <div>NOW SERVING</div>
        <div className="pl-6">Counter</div>
      </div>

          <div className="flex-1 space-y-4 overflow-y-auto">
            {servingQueue.map(item => (
             <div
                key={item.queueNumber}
                className={`rounded-lg p-1 grid grid-cols-[2fr_1fr] items-center
                  transition-all duration-500
                  ${
                    flash.includes(String(item.queueNumber))
                      ? 'bg-red-600 animate-pulse shadow-lg shadow-red-500/50'
                      : 'bg-white'
                  }
                `}
              >
            <span className="text-8xl font-bold text-black">
              {item.queueNumber}
            </span>

            <span className="text-8xl font-bold text-black">
              {item.servicePointName}
            </span>
          </div>
              
            ))}
          </div>
        </div>

        {/* Video / Welcome + Missed */}
        <div className="w-1/2 flex flex-col overflow-hidden">
          {isVideoEnabled && videoPlaylist.length > 0 ? <VideoPlaylistPlayer playlist={videoPlaylist} onError={() => setIsVideoEnabled(false)} /> : <DefaultWelcomeScreen />}

          {/* Missed Queue */}
          <div className="h-72 bg-white p-4 border-t border-red-500">
            <h2 className="text-2xl font-bold text-red-600 mb-2 text-center">MISSED QUEUE</h2>
            <div className="grid grid-cols-3 gap-3">
              {visibleMissQueues.map(item => (
                <div key={item.queueNumber} className={`bg-red-50 border-2 border-red-200 rounded-lg p-0 text-center transition-all duration-300 ${flash.includes(String(item.queueNumber)) ? 'bg-red-200 border-red-400 animate-pulse' : ''}`}>
                  <span className="text-2xl font-bold text-red-600">{item.queueNumber}</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      </div>

      {/* Bottom Marquee */}
      <div className="fixed bottom-0 w-full bg-red-600 text-white overflow-hidden h-16 flex items-center">
        <div className="marquee text-3xl font-bold">{marqueeText}</div>
      </div>
    </div>
  );
};

export default DisplayTv;

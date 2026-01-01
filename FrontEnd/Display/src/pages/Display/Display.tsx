//For signage os

// import React, { useEffect, useState, useRef } from 'react';
// import { useNavigate } from 'react-router-dom';
// import { fetchServingQueueApi, fetchMissedQueueApi, fetchMarqueeApi } from '../../api/displayApi';
// import { DisplayQueueItem } from '../../types/Queue';
// import { useDisplaySignalR } from '../../context/SignalRContextDisplay';
// import { flashAndSound, initDoorbellAudio } from './utils/queueNotification';
// import { getJwtToken, isDisplayAuthenticated, clearDisplayConfig, saveDisplayConfig } from './utils/displayStorage';
// import { generateJwtTokenApi } from '../../api/displayApi';
// import { useSearchParams } from 'react-router-dom';
// import { VideoManager } from '../webOSNative/VideoManager';

// // Clock component
// const ClockDisplay: React.FC<{ className?: string }> = ({ className }) => {
//   const [currentTime, setCurrentTime] = useState(new Date());

//   useEffect(() => {
//     const timer = setInterval(() => setCurrentTime(new Date()), 6000);
//     return () => clearInterval(timer);
//   }, []);

//   return (
//     <div className={className}> 
//       <p className="text-3xl">{currentTime.toLocaleDateString('en-US', { weekday: 'short', month: 'short', day: 'numeric' })}</p>
//       <p className="text-6xl font-bold">{currentTime.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: true })}</p>
//     </div>
//   );
// };

// // Welcome screen
// const WelcomeClockDisplay: React.FC = () => {
//   const [currentTime, setCurrentTime] = useState(new Date());

//   useEffect(() => {
//     const timer = setInterval(() => setCurrentTime(new Date()), 6000);
//     return () => clearInterval(timer);
//   }, []);

//   return (
//     <div className="text-white text-3xl mt-4 font-semibold text-center">
//       <p>{currentTime.toLocaleDateString('en-US', { weekday: 'short', month: 'short', day: 'numeric' })}</p>
//       <p className="text-6xl font-bold mt-2">{currentTime.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: true })}</p>
//     </div>
//   );
// };

// const LocalVideoPlayer: React.FC<{ 
//   localVideoPath: string; 
//   onError: () => void; 
// }> = React.memo(({ localVideoPath, onError }) => {
//   const videoRef = useRef<HTMLVideoElement>(null);
//   const [isReady, setIsReady] = useState(false);
//   const loadedPathRef = useRef<string>('');

//   useEffect(() => {
//     const video = videoRef.current;
//     if (!video || !localVideoPath) return;

//     if (loadedPathRef.current === localVideoPath) {
//       console.log('[LocalVideo] Source already loaded, skipping');
//       return;
//     }

//     console.log('[LocalVideo] Loading new video:', localVideoPath);
//     setIsReady(false);

//     const handleCanPlay = () => {
//       console.log('[LocalVideo] playing');
//       setIsReady(true);
//       loadedPathRef.current = localVideoPath;
      
//       // Play with sound (no muted needed for webOS Signage)
//       video.play().catch((err) => {
//         console.error('[LocalVideo] Play failed:', err);
//         if (!err.message?.includes('interrupted')) {
//           onError();
//         }
//       });
//     };

//     const handleError = (e: Event) => {
//       console.error('[LocalVideo] Video error:', e);
//       const video = videoRef.current;
//       if (video?.error) {
//         console.error('[LocalVideo] Error details:', {
//           code: video.error.code,
//           message: video.error.message,
//           currentSrc: video.currentSrc,
//           src: video.src,
//         });
//       }
//       onError();
//     };

//     video.addEventListener('canplay', handleCanPlay);
//     video.addEventListener('error', handleError);
    
//     video.src = localVideoPath;
//     video.load();

//     return () => {
//       video.removeEventListener('canplay', handleCanPlay);
//       video.removeEventListener('error', handleError);
//       video.pause();
//     };
//   }, [localVideoPath, onError]);

//   return (
//     <div className="flex-1 relative bg-black flex items-center justify-center">
//       <video
//         ref={videoRef}
//         autoPlay
//         loop
//         playsInline
//         // NO muted - webOS Signage supports AAC audio
//         className="w-full h-full object-cover"
//         style={{ opacity: isReady ? 1 : 0 }}
//       />
//       {!isReady && (
//         <div className="absolute inset-0 flex items-center justify-center text-white text-2xl">
//           Loading video...
//         </div>
//       )}
//       <ClockDisplay className="absolute top-4 right-4 bg-black bg-opacity-60 text-white p-3 rounded-lg" />
//     </div>
//   );
// }, (prevProps, nextProps) => {
//   return prevProps.localVideoPath === nextProps.localVideoPath;
// });
// LocalVideoPlayer.displayName = 'LocalVideoPlayer';

// // Default welcome screen
// const DefaultWelcomeScreen: React.FC = React.memo(() => (
//   <div className="flex-1 relative flex flex-col font-sans overflow-hidden inset-0 items-center justify-center" style={{ backgroundColor: '#FF0008' }}>
//     <div className="absolute inset-0 opacity-30">
//       <div className="w-full h-full bg-gradient-to-r from-transparent via-white to-transparent transform rotate-12"></div>
//     </div>
//     <div className="relative z-10 text-center">
//       <div className="mb-8">
//         <h1 className="text-8xl font-bold text-white drop-shadow-2xl transform">Welcome!</h1>
//         <WelcomeClockDisplay />
//       </div>
//       <div className="flex justify-center space-x-4 mt-8">
//         <div className="w-4 h-4 bg-white rounded-full animate-bounce"></div>
//         <div className="w-4 h-4 bg-white rounded-full animate-bounce" style={{ animationDelay: '0.1s' }}></div>
//         <div className="w-4 h-4 bg-white rounded-full animate-bounce" style={{ animationDelay: '0.2s' }}></div>
//       </div>
//     </div>
//   </div>
// ));
// DefaultWelcomeScreen.displayName = 'DefaultWelcomeScreen';

// const DisplayTv: React.FC = () => {
//   const navigate = useNavigate();
//   const [missQueuePage, setMissQueuePage] = useState(0);
//   const [flash, setFlash] = useState<string[]>([]);
//   const [servingQueue, setServingQueue] = useState<DisplayQueueItem[]>([]);
//   const [missedQueue, setMissedQueue] = useState<DisplayQueueItem[]>([]);
//   const [_loading, setLoading] = useState(true);
//   const [marqueeText, setMarqueeText] = useState("Loading...");

//   // NEW VIDEO STATE - now stores local file path
//   const [localVideoPath, setLocalVideoPath] = useState<string>("");
//   const [isVideoEnabled, setIsVideoEnabled] = useState(false);
//   const videoManagerRef = useRef<VideoManager | null>(null);
  
//   const { displayHub, reconnectTick, isConnected } = useDisplaySignalR();
//   const [checkingAuth, setCheckingAuth] = useState(true);
//   const [searchParams] = useSearchParams();
//   const code = searchParams.get('code');

//     useEffect(() => {
//     initDoorbellAudio();
//   }, []);

//   useEffect(() => {
//     const authenticate = async () => {
//       clearDisplayConfig();
//       if (isDisplayAuthenticated()) {
//         setCheckingAuth(false);
//         return;
//       }

//       if (code) {
//         const token = await generateJwtTokenApi(code);
//         saveDisplayConfig(token);
//         setCheckingAuth(false);
//         return;
//       }
//       navigate('/DisplayHome', { replace: true });
//     };

//     authenticate();
//   }, [searchParams, navigate]);


  

//   const loadQueues = async () => {
//     try {
//       const jwt = getJwtToken();
//       if (!jwt) throw new Error('No token');

//       const [serving, missed] = await Promise.all([
//         fetchServingQueueApi(jwt),
//         fetchMissedQueueApi(jwt),
//       ]);

//       setServingQueue(serving);
//       setMissedQueue(missed);

//       return { serving, missed };
      
//     } catch {
//       //clearDisplayConfig();
//       //navigate('/DisplayHome', { replace: true });
//       return { serving: [], missed: [] };

//     } finally {
//       setLoading(false);
//     }
//   };

//   const loadMarquee = async () => {
//     try {
//       const jwt = getJwtToken();
//       if (!jwt) throw new Error('No token');

//       const [marquee] = await Promise.all([
//         fetchMarqueeApi(jwt)
//       ]);

//       setMarqueeText(marquee);
//     } catch {
//       setMarqueeText("Failed to load text...");
//     } 
//   };

//    useEffect(() => {
//   if (checkingAuth || !isConnected) return;
//   loadQueues();
//   loadMarquee();
// }, [checkingAuth, isConnected, reconnectTick]);

//   // NEW VIDEO INITIALIZATION - uses VideoManager
//   useEffect(() => {
//     const initializeVideo = async () => {
//       const manager = new VideoManager(
//         (localPath) => {
//           console.log('[DisplayTv] Video ready:', localPath);
//           setLocalVideoPath(localPath);
//           setIsVideoEnabled(true);
//         },
//         () => {
//           console.log('[DisplayTv] No video available');
//           setLocalVideoPath("");
//           setIsVideoEnabled(false);
//         },
//         (err) => {
//           console.error('[DisplayTv] Video error:', err);
//           setIsVideoEnabled(false);
//         }
//       );

//       videoManagerRef.current = manager;
//       await manager.initialize();
//     };

//     initializeVideo();
//   }, []);

//   useEffect(() => {
//     if (!missedQueue || missedQueue.length <= 6) return;
//     const interval = setInterval(() => {
//       setMissQueuePage(prev => (prev + 1) % Math.ceil(missedQueue.length / 6));
//     }, 10000);
//     return () => clearInterval(interval);
//   }, [missedQueue]);

//   const startIndex = missQueuePage * 6;
//   const visibleMissQueues = missedQueue.slice(startIndex, startIndex + 6);

//   // SignalR handlers
//   useEffect(() => {
//     if (!displayHub) return;

//     const handlers = {
//       QueueCreated: (_q: string) => loadQueues(),

//       QueueStatusChanged: async (q: string) => { 
//         const { serving } = await loadQueues();
//         if (serving.some(item => String(item.queueNumber) === q)) {
//           flashAndSound(q, setFlash);
//         }
//       },
  
//       QueueRecalled: async (q: string) => { 
//         const { serving } = await loadQueues();
//         if (serving.some(item => String(item.queueNumber) === q)) {
//           flashAndSound(q, setFlash);
//         }
//       },
//       QueueMissed: loadQueues,
//       QueueEnded: loadQueues,
//       QueueTransferred: loadQueues,
//       QueuesArchived: loadQueues,
      
//       VideosUpdated: async (urls: string[]) => {
//         console.log('[DisplayTv] VideosUpdated event:', urls);
//         if (videoManagerRef.current) {
//           await videoManagerRef.current.handleVideoUpdate(urls);
//         }
//       },
//     };

//     Object.entries(handlers).forEach(([event, handler]) => displayHub.on(event, handler));

//     return () => {
//       Object.entries(handlers).forEach(([event, handler]) => displayHub.off(event, handler));
//     };
//   }, [displayHub]);

//   if (checkingAuth) {
//     return (
//       <div className="h-screen flex items-center justify-center text-white text-2xl bg-gray-900">
//         Connecting display…
//       </div>
//     );
//   }

//   return (
//     <div className="h-screen w-screen bg-gray-900 flex flex-col font-sans overflow-hidden fixed inset-0">
//       <div className="flex-1 flex overflow-hidden">
        
//         {/* Serving Queue */}
//         <div className="w-1/2 bg-white p-1 flex flex-col overflow-hidden">
//         <div className="w-full  flex items-center" style={{ backgroundColor: '#FF0008' }}>
//           <img
//             src="/images/logo.svg"
//            className="w-2/3 "
//             alt="Logo"
//           />
//           </div>
//           <div className="max-w-4xl grid grid-cols-[2fr_1fr] items-center text-5xl font-bold bg-white py-1 mb-1">
//             <div>NOW SERVING</div>
//             <div className="text-5xl">COUNTER</div>
//           </div>
//           <div className="flex-1 space-y-4 overflow-y-auto">
//             {servingQueue.map(item => (
//               <div
//                 key={item.queueNumber}
//                 className="rounded-lg p-1 grid grid-cols-[2fr_1fr] items-center relative overflow-hidden"
//               >
//                 {/* Flashing background layer - separate from content */}
//                 <div
//                   className={`absolute inset-0 rounded-lg transition-all duration-500
//                     ${flash.includes(String(item.queueNumber))
//                       ? 'animate-pulse shadow-lg shadow-white'
//                       : ''
//                     }`}
//                   style={{
//                     backgroundColor: flash.includes(String(item.queueNumber)) ? '#DC2626' : '#FFFFFF'
//                   }}
//                 />
                
//                 {/* Content layer - no transitions */}
//                 <span className="text-8xl font-bold text-black relative z-10">
//                   {item.queueNumber}
//                 </span>
//                 <span className="text-8xl font-bold text-black relative z-10">
//                   {item.servicePointName}
//                 </span>
//               </div>
//             ))}
//           </div>
//         </div>

//         {/* Video / Welcome + Missed */}
//         <div className="w-1/2 flex flex-col overflow-hidden">
//           {/* NEW VIDEO PLAYER - plays from local file */}
//           {isVideoEnabled && localVideoPath ? (
//             <LocalVideoPlayer 
//               localVideoPath={localVideoPath} 
//               onError={() => setIsVideoEnabled(false)} 
//             />
//           ) : (
//             <DefaultWelcomeScreen />
//           )}

//           {/* Missed Queue */}
//           <div className="h-72 bg-white p-4 border-t border-red-500">
//             <h2 className="text-3xl font-bold text-red-600 mb-2 text-center">MISSED QUEUE</h2>
//             <div className="grid grid-cols-3 gap-3">
//               {visibleMissQueues.map(item => (
//                 <div key={item.queueNumber} className={`bg-red-50 border-2 border-red-200 rounded-lg py-1 text-center`}>
//                   <span className="text-6xl font-bold text-red-600">{item.queueNumber}</span>
//                 </div>
//               ))}
//             </div>
//           </div>
//         </div>
//       </div>

//       {/* Bottom Marquee */}
//       <div className="fixed bottom-0 w-full text-white overflow-hidden h-16 flex items-center"  style={{ backgroundColor: '#FF0001' }}>
//         <div className="marquee text-4xl font-bold">{marqueeText}&nbsp;&nbsp;&nbsp;</div>
//       </div>
//     </div>
//   );
// };

// export default DisplayTv;
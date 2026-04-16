import React, { useEffect, useState } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import {
  fetchServingQueueApi,
  fetchMissedQueueApi,
  fetchMarqueeApi,
  generateJwtTokenApi,
} from "../../api/displayApi";
import { DisplayQueueItem } from "../../types/Queue";
import { useDisplaySignalR } from "../../context/SignalRContextDisplay";
import { flashAndSound, initDoorbellAudio } from "./utils/queueNotification";
import {
  getJwtToken,
  isDisplayAuthenticated,
  clearDisplayConfig,
  saveDisplayConfig,
} from "./utils/displayStorage";

const DisplayTv: React.FC = () => {
  const navigate = useNavigate();
  const [missQueuePage, setMissQueuePage] = useState(0);
  const [flash, setFlash] = useState<string[]>([]);
  const [servingQueue, setServingQueue] = useState<DisplayQueueItem[]>([]);
  const [missedQueue, setMissedQueue] = useState<DisplayQueueItem[]>([]);
  const [_loading, setLoading] = useState(true);
  const [marqueeText, setMarqueeText] = useState("Loading...");
  const { displayHub, reconnectTick, isConnected } = useDisplaySignalR();
  const [checkingAuth, setCheckingAuth] = useState(true);
  const [searchParams] = useSearchParams();
  const code = searchParams.get("code");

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

      if (!code) {
        setCheckingAuth(false);
        navigate("/DisplayHome", { replace: true });
        return;
      }

      try {
        const token = await generateJwtTokenApi(code);
        if (!token) throw new Error("Invalid display code");

        saveDisplayConfig(token);
        setCheckingAuth(false);
      } catch (err) {
        console.error(err);
        clearDisplayConfig();
        setCheckingAuth(false);
        navigate("/DisplayHome", { replace: true });
      }
    };

    authenticate();
  }, [code, navigate]);

  const loadQueues = async () => {
    try {
      const jwt = getJwtToken();
      if (!jwt) throw new Error("No token");

      const [serving, missed] = await Promise.all([
        fetchServingQueueApi(jwt),
        fetchMissedQueueApi(jwt),
      ]);

      setServingQueue(serving);
      setMissedQueue(missed);

      return { serving, missed };
    } catch {
      return { serving: [], missed: [] };
    } finally {
      setLoading(false);
    }
  };

  const loadMarquee = async () => {
    try {
      const jwt = getJwtToken();
      if (!jwt) throw new Error("No token");

      const marquee = await fetchMarqueeApi(jwt);
      setMarqueeText(marquee);
    } catch {
      setMarqueeText("Failed to load text...");
    }
  };

  useEffect(() => {
    if (checkingAuth || !isConnected) return;
    loadQueues();
    loadMarquee();
  }, [checkingAuth, isConnected, reconnectTick]);

  useEffect(() => {
    if (!missedQueue || missedQueue.length <= 8) return;
    const interval = setInterval(() => {
      setMissQueuePage(
        (prev) => (prev + 1) % Math.ceil(missedQueue.length / 8),
      );
    }, 10000);
    return () => clearInterval(interval);
  }, [missedQueue]);

  const startIndex = missQueuePage * 8;
  const visibleMissQueues = missedQueue.slice(startIndex, startIndex + 8);

  const moveQueueToTop = (
    prev: DisplayQueueItem[],
    queueNumber: string,
  ): DisplayQueueItem[] => {
    const index = prev.findIndex((q) => String(q.queueNumber) === queueNumber);
    if (index === -1) return prev; // Queue not found, don't change order

    const item = prev[index];

    return [item, ...prev.slice(0, index), ...prev.slice(index + 1)];
  };

  // SignalR handlers
  useEffect(() => {
    if (!displayHub) return;

    const handlers = {
      QueueCreated: loadQueues,

      QueueStatusChanged: async (q: string) => {
        const existsInCurrent = servingQueue.some(
          (item) => String(item.queueNumber) === q,
        );

        if (existsInCurrent) {
          flashAndSound(q, setFlash);
          setServingQueue((prev) => moveQueueToTop(prev, q));
        } else {
          const { serving } = await loadQueues();

          if (serving.some((item) => String(item.queueNumber) === q)) {
            flashAndSound(q, setFlash);
            setServingQueue(moveQueueToTop(serving, q));
          }
        }
      },

      QueueRecalled: async (q: string) => {
        const existsInCurrent = servingQueue.some(
          (item) => String(item.queueNumber) === q,
        );

        if (existsInCurrent) {
          flashAndSound(q, setFlash);
          setServingQueue((prev) => moveQueueToTop(prev, q));
        } else {
          const { serving } = await loadQueues();
          if (serving.some((item) => String(item.queueNumber) === q)) {
            flashAndSound(q, setFlash);
            setServingQueue(moveQueueToTop(serving, q));
          }
        }
      },
      QueueMissed: loadQueues,
      QueueEnded: loadQueues,
      QueueTransferred: loadQueues,
      QueuesArchived: loadQueues,
    };

    Object.entries(handlers).forEach(([event, handler]) =>
      displayHub.on(event, handler),
    );

    return () => {
      Object.entries(handlers).forEach(([event, handler]) =>
        displayHub.off(event, handler),
      );
    };
  }, [displayHub]);

  if (checkingAuth) {
    return (
      <div className="h-full w-full flex items-center justify-center text-white text-2xl bg-gray-900">
        Connecting display…
      </div>
    );
  }

  const displaySlots = Array.from(
    { length: 6 },
    (_, index) => servingQueue[index] || null,
  );

  return (
    <div className="w-full h-full bg-white flex flex-col font-sans overflow-hidden">
      <div className="w-full flex py-4 bg-primary">
        <img src="/images/lglogo.png" className="h-28 px-4" alt="Logo" />
      </div>

      <div className="w-full grid grid-cols-[1fr_1fr] items-center text-[4vw] font-bold bg-white px-[6vw]">
        <div className="text-center">NOW SERVING</div>
        <div className="text-center">COUNTER</div>
      </div>

      <div className="h-[88vh] px-[6vw] overflow-hidden">
        <div className="grid h-full gap-[1vh]">
          {displaySlots.map((item, index) => (
            <div
              key={item?.queueNumber ?? `empty-${index}`}
              className="relative rounded-lg grid grid-cols-[1fr_1fr] items-center overflow-hidden"
            >
              {item ? (
                <>
                  <div
                    className={`absolute inset-0 rounded-lg z-0 transition-all duration-500
                  ${
                    flash.includes(String(item.queueNumber))
                      ? "animate-pulse shadow-lg shadow-white"
                      : ""
                  }`}
                    style={{
                      backgroundColor: flash.includes(String(item.queueNumber))
                        ? "#FD312E"
                        : "#FFFFFF",
                    }}
                  />

                  <div className="relative z-10 flex items-center justify-center">
                    <span className="text-[4vw] font-bold text-black leading-none">
                      {item.queueNumber}
                    </span>
                  </div>

                  <div className="relative z-10 flex items-center justify-center">
                    <span className="text-[4vw] font-bold text-black leading-none">
                      {item.servicePointName}
                    </span>
                  </div>
                </>
              ) : (
                <div className="col-span-2" />
              )}
            </div>
          ))}
        </div>
      </div>

      <div
        className="w-full bg-white px-8 py-1 border-t-4"
        style={{ borderColor: "bg-primary" }}
      >
        <h2
          className="text-4xl font-bold mb-1 text-center"
          style={{ color: "bg-primary" }}
        >
          MISSED QUEUE
        </h2>
        <div className="flex justify-center min-h-[120px] items-center">
          {visibleMissQueues.map((item) => (
            <div
              key={item.queueNumber}
              className="rounded-lg py-1 px-3 text-center mx-3"
              style={{ backgroundColor: "color-bg" }}
            >
              <span
                className="text-6xl font-bold"
                style={{ color: "bg-primary" }}
              >
                {item.queueNumber}
              </span>
            </div>
          ))}
        </div>
      </div>

      <div
        className="w-full text-white overflow-hidden h-16 flex items-center mt-auto"
        style={{ backgroundColor: "bg-primary" }}
      >
        <div className="marquee text-4xl font-bold">{marqueeText}</div>
      </div>
    </div>
  );
};

export default DisplayTv;

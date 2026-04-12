import { useEffect, useRef } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import KioskTimer from './KioskTimer'

export const useKioskTimer = (timeoutDuration = 10000) => {
  const navigate = useNavigate();
  const location = useLocation();
  const timerRef = useRef<KioskTimer | null>(null);

  useEffect(() => {
    // Don't start timer if already on kiosk home
    if (location.pathname === '/walkinservice') {
      return;
    }

    const timer = new KioskTimer(
      timeoutDuration,
      () => {
        navigate('/walkinservice');
      }
    );

    timer.start();
    timerRef.current = timer;

    return () => {
      if (timerRef.current) {
        timerRef.current.stop();
      }
    };
  }, [navigate, timeoutDuration, location.pathname]);
};
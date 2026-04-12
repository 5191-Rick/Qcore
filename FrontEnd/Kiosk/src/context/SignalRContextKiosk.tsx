// src/context/KioskSignalRContext.tsx
import React, { createContext, useContext, useEffect, useRef, useState } from 'react';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { config } from '../config';

interface KioskSignalRContextType {
  kioskHub: HubConnection | null;
  isConnected: boolean;
}

const KioskSignalRContext = createContext<KioskSignalRContextType>({
  kioskHub: null,
  isConnected: false
});

KioskSignalRContext.displayName = 'KioskSignalRContext';

export const useKioskSignalR = (): KioskSignalRContextType => {
  const context = useContext(KioskSignalRContext);
  if (!context) {
    throw new Error('useKioskSignalR must be used within KioskSignalRProvider');
  }
  return context;
};

export const KioskSignalRProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [kioskHub, setKioskHub] = useState<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState<boolean>(false);
  const kioskRef = useRef<HubConnection | null>(null);

  useEffect(() => {
    const initKioskConnection = async () => {
      if (kioskRef.current) return;

      const baseURL = config.signalRUrl;

      try {
        const kioskConn = new HubConnectionBuilder()
          .withUrl(`${baseURL}/kioskHub`, {
            withCredentials: true
          })
          .withAutomaticReconnect()
          .build();

        // Set up connection event handlers
        kioskConn.onclose(() => {
          setIsConnected(false);
          console.log('Kiosk SignalR disconnected');
        });

        kioskConn.onreconnecting(() => {
          setIsConnected(false);
          console.log('Kiosk SignalR reconnecting...');
        });

        kioskConn.onreconnected(() => {
          setIsConnected(true);
          console.log('Kiosk SignalR reconnected');
        });

        await kioskConn.start();
        setKioskHub(kioskConn);
        setIsConnected(true);
        kioskRef.current = kioskConn;
        console.log('Kiosk SignalR connected');

      } catch (err) {
        console.error('Kiosk SignalR connection error:', err);
        setIsConnected(false);
      }
    };

    initKioskConnection();

    return () => {
      if (kioskRef.current) {
        kioskRef.current.stop();
        kioskRef.current = null;
        setKioskHub(null);
        setIsConnected(false);
      }
    };
  }, []);

  return (
    <KioskSignalRContext.Provider value={{ kioskHub, isConnected }}>
      {children}
    </KioskSignalRContext.Provider>
  );
};


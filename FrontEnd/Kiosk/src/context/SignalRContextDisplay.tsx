// src/context/DisplaySignalRContext.tsx
import React, { createContext, useContext, useEffect, useRef, useState } from 'react';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { config } from '../config';

interface DisplaySignalRContextType {
  displayHub: HubConnection | null;
  isConnected: boolean;
}

const DisplaySignalRContext = createContext<DisplaySignalRContextType>({
  displayHub: null,
  isConnected: false
});

DisplaySignalRContext.displayName = 'DisplaySignalRContext';

export const useDisplaySignalR = (): DisplaySignalRContextType => {
  const context = useContext(DisplaySignalRContext);
  if (!context) {
    throw new Error('useDisplaySignalR must be used within DisplaySignalRProvider');
    
  }
  return context;
};

export const DisplaySignalRProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [displayHub, setDisplayHub] = useState<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState<boolean>(false);
  const displayRef = useRef<HubConnection | null>(null);

  useEffect(() => {
    const initDisplayConnection = async () => {
      if (displayRef.current) return;

      const baseURL = config.signalRUrl;

      try {
        const displayConn = new HubConnectionBuilder()
          .withUrl(`${baseURL}/displayHub`, {
            withCredentials: true
          })
          .withAutomaticReconnect()
          .build();

        // Set up connection event handlers
        displayConn.onclose(() => {
          setIsConnected(false);
          console.log('Display SignalR disconnected');
        });

        displayConn.onreconnecting(() => {
          setIsConnected(false);
          console.log('Display SignalR reconnecting...');
        });

        displayConn.onreconnected(() => {
          setIsConnected(true);
          console.log('Display SignalR reconnected');
        });

        await displayConn.start();
        setDisplayHub(displayConn);
        setIsConnected(true);
        displayRef.current = displayConn;
        console.log('Display SignalR connected');

      } catch (err) {
        console.error('Display SignalR connection error:', err);
        setIsConnected(false);
      }
    };

    initDisplayConnection();

    return () => {
      if (displayRef.current) {
        displayRef.current.stop();
        displayRef.current = null;
        setDisplayHub(null);
        setIsConnected(false);
      }
    };
  }, []);

  return (
    <DisplaySignalRContext.Provider value={{ displayHub, isConnected }}>
      {children}
    </DisplaySignalRContext.Provider>
  );
};

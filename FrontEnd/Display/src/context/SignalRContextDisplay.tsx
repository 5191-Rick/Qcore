import React, { createContext, useContext, useEffect, useRef, useState } from 'react';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { config } from '../config';

interface DisplaySignalRContextType {
  displayHub: HubConnection | null;
  isConnected: boolean;
  reconnectTick: number;
}

const DisplaySignalRContext = createContext<DisplaySignalRContextType>({
  displayHub: null,
  isConnected: false,
  reconnectTick: 0
});

export const useDisplaySignalR = (): DisplaySignalRContextType => {
  const context = useContext(DisplaySignalRContext);
  if (!context) {
    throw new Error('useDisplaySignalR must be used within DisplaySignalRProvider');
  }
  return context;
};

export const DisplaySignalRProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [displayHub, setDisplayHub] = useState<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState(false);
  const [reconnectTick, setReconnectTick] = useState(0);
  const displayRef = useRef<HubConnection | null>(null);
  const reconnectIntervalRef = useRef<NodeJS.Timeout | null>(null);

  useEffect(() => {
    const initDisplayConnection = async () => {
      if (displayRef.current) return;

      const baseURL = config.signalRUrl;

      const displayConn = new HubConnectionBuilder()
        .withUrl(`${baseURL}/displayHub`, { withCredentials: true })
        .withAutomaticReconnect()
        .build();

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
        setReconnectTick(t => t + 1);
        console.log('Display SignalR reconnected');
      });

      try {
        await displayConn.start();
        displayRef.current = displayConn;
        setDisplayHub(displayConn);
        setIsConnected(true);
        console.log('Display SignalR connected');
      } catch (err) {
        console.error('Display SignalR connection error:', err);
        setIsConnected(false);
      }
    };

    initDisplayConnection();

    // Interval to keep trying reconnection every 3 seconds
    reconnectIntervalRef.current = setInterval(async () => {
      if (displayRef.current?.state === HubConnectionState.Disconnected) {
        console.log('Attempting manual reconnection...');
        try {
          await displayRef.current.start();
          setIsConnected(true);
          setReconnectTick(t => t + 1);
          console.log('Display SignalR manually reconnected');
        } catch (err) {
          console.error('Manual reconnection failed:', err);
        }
      }
    }, 3000);

    return () => {
      if (reconnectIntervalRef.current) {
        clearInterval(reconnectIntervalRef.current);
      }
      displayRef.current?.stop();
      displayRef.current = null;
      setDisplayHub(null);
      setIsConnected(false);
    };
  }, []);

  return (
    <DisplaySignalRContext.Provider value={{ displayHub, isConnected, reconnectTick }}>
      {children}
    </DisplaySignalRContext.Provider>
  );
};
import React, { createContext, useContext, useEffect, useRef, useState } from 'react';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';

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
  const reconnectTimeoutRef = useRef<NodeJS.Timeout | null>(null);
  const isManuallyClosedRef = useRef(false);

  useEffect(() => {
    const initDisplayConnection = async () => {
      if (displayRef.current) return;

      const baseURL = import.meta.env.VITE_SIGNALR_URL;

      const displayConn = new HubConnectionBuilder()
        .withUrl(`${baseURL}/displayHub`, { withCredentials: true })
        .withAutomaticReconnect([0, 2000, 5000, 10000, 30000]) // Custom retry delays
        .build();

    
      const attemptReconnect = async () => {
        if (isManuallyClosedRef.current) return;
        
        if (reconnectTimeoutRef.current) {
          clearTimeout(reconnectTimeoutRef.current);
        }

        if (displayRef.current?.state === HubConnectionState.Disconnected) {
          try {
            console.log('Attempting manual reconnection...');
            await displayRef.current.start();
            setIsConnected(true);
            setReconnectTick(t => t + 1);
            console.log('Display SignalR manually reconnected');
          } catch (err) {
            console.error('Manual reconnection failed:', err);
            // Retry after 5 seconds
            reconnectTimeoutRef.current = setTimeout(attemptReconnect, 5000);
          }
        }
      };

      displayConn.onclose((error) => {
        setIsConnected(false);
        console.log('Display SignalR disconnected', error);
        
        if (!isManuallyClosedRef.current) {
          reconnectTimeoutRef.current = setTimeout(attemptReconnect, 5000);
        }
      });

      displayConn.onreconnecting((error) => {
        setIsConnected(false);
        console.log('Display SignalR reconnecting...', error);
      });

      displayConn.onreconnected((connectionId) => {
        setIsConnected(true);
        setReconnectTick(t => t + 1);
        console.log('Display SignalR reconnected', connectionId);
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
        // Attempt reconnection
        reconnectTimeoutRef.current = setTimeout(attemptReconnect, 5000);
      }
    };

    initDisplayConnection();

    return () => {
      isManuallyClosedRef.current = true;
      if (reconnectTimeoutRef.current) {
        clearTimeout(reconnectTimeoutRef.current);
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
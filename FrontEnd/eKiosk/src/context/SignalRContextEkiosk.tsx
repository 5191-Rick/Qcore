import React, { createContext, useContext, useEffect, useRef, useState } from 'react';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { config } from '../config';

interface ETicketSignalRContextType {
  eTicketHub: HubConnection | null;
  isConnected: boolean;
  subscribeToQueue: (queueGuid: string, serviceGuid: string) => Promise<void>;
}

const SignalRContextEkiosk = createContext<ETicketSignalRContextType>({
  eTicketHub: null,
  isConnected: false,
  subscribeToQueue: async () => {}
});

SignalRContextEkiosk.displayName = 'ETicketSignalRContext';

export const useETicketSignalR = (): ETicketSignalRContextType => {
 
  return  useContext(SignalRContextEkiosk);
};

export const ETicketSignalRProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [eTicketHub, setETicketHub] = useState<HubConnection | null>(null);
  const [isConnected, setIsConnected] = useState<boolean>(false);
  const eTicketRef = useRef<HubConnection | null>(null);

  useEffect(() => {
    const initETicketConnection = async () => {
      if (eTicketRef.current) return;

      const baseURL = config.signalRUrl;

      try {
        const eTicketConn = new HubConnectionBuilder()
          .withUrl(`${baseURL}/eKioskHub`, {
            withCredentials: true
          })
          .withAutomaticReconnect()
          .build();

        eTicketConn.onclose(() => {
          setIsConnected(false);
          console.log('ETicket SignalR disconnected');
        });

        eTicketConn.onreconnecting(() => {
          setIsConnected(false);
          console.log('ETicket SignalR reconnecting...');
        });

        eTicketConn.onreconnected(() => {
          setIsConnected(true);
          console.log('ETicket SignalR reconnected');
        });

        await eTicketConn.start();
        setETicketHub(eTicketConn);
        setIsConnected(true);
        eTicketRef.current = eTicketConn;
        console.log('ETicket SignalR connected');

      } catch (err) {
        console.error('ETicket SignalR connection error:', err);
        setIsConnected(false);
      }
    };

    initETicketConnection();

    return () => {
      if (eTicketRef.current) {
        eTicketRef.current.stop();
        eTicketRef.current = null;
        setETicketHub(null);
        setIsConnected(false);
      }
    };
  }, []);

  // Helper function to subscribe to a queue's updates
 const prevServiceGuid = useRef<string | null>(null);
const prevQueueGuid = useRef<string | null>(null);

const subscribeToQueue = async (queueGuid: string, serviceGuid: string) => {
  if (!eTicketRef.current || !isConnected) return;

  try {
    // exit previous groups if existed
    if (prevServiceGuid.current && prevQueueGuid.current) {
      console.log("Leaving previous groups:", prevServiceGuid.current, prevQueueGuid.current);
      await eTicketRef.current.invoke("RemoveFromGroup", prevServiceGuid.current, prevQueueGuid.current);
    }

    // join new groups
    console.log("Joining new groups:", serviceGuid, queueGuid);
    await eTicketRef.current.invoke("AddToGroup", serviceGuid, queueGuid);

    // Save new ones
    prevServiceGuid.current = serviceGuid;
    prevQueueGuid.current = queueGuid;

  } catch (err) {
    console.error("Failed to subscribe to queue:", err);
  }
};
  return (
    <SignalRContextEkiosk.Provider value={{ 
      eTicketHub, 
      isConnected, 
      subscribeToQueue 
    }}>
      {children}
    </SignalRContextEkiosk.Provider>
  );
};
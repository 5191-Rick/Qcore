import React, { useEffect } from 'react';
import { useDisplaySignalR } from '../../context/SignalRContextDisplay';

const Test: React.FC = () => {
  const { displayHub } = useDisplaySignalR();

  useEffect(() => {
    if (!displayHub) {
      console.warn('[SignalR Test] Hub not ready');
      return;
    }

    console.log('[SignalR Test] Hub connected');

    const onQueueCreated = (queueNumber: string) => {
      console.log('[QueueCreated]', queueNumber);
    };

    const onQueueStatusChanged = (queueNumber: string) => {
      console.log('[QueueStatusChanged]', queueNumber);
    };

    const onQueueRecalled = (queueNumber: string) => {
      console.log('[QueueRecalled]', queueNumber);
    };

    const onQueueMissed = (queueNumber: string) => {
      console.log('[QueueMissed]', queueNumber);
    };

    const onQueueEnded = (queueNumber: string) => {
      console.log('[QueueEnded]', queueNumber);
    };

    const onQueueTransferred = (queueNumber: string) => {
      console.log('[QueueTransferred]', queueNumber);
    };

    displayHub.on('QueueCreated', onQueueCreated);
    displayHub.on('QueueStatusChanged', onQueueStatusChanged);
    displayHub.on('QueueRecalled', onQueueRecalled);
    displayHub.on('QueueMissed', onQueueMissed);
    displayHub.on('QueueEnded', onQueueEnded);
    displayHub.on('QueueTransferred', onQueueTransferred);

    return () => {
      displayHub.off('QueueCreated', onQueueCreated);
      displayHub.off('QueueStatusChanged', onQueueStatusChanged);
      displayHub.off('QueueRecalled', onQueueRecalled);
      displayHub.off('QueueMissed', onQueueMissed);
      displayHub.off('QueueEnded', onQueueEnded);
      displayHub.off('QueueTransferred', onQueueTransferred);
    };
  }, [displayHub]);

  return (
    <div className="min-h-screen bg-gray-900 text-white p-6">
      <h1 className="text-3xl font-bold">
        Test 
      </h1>
    </div>
  );
};

export default Test;

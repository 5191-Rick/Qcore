import React, { useEffect, useState } from 'react';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { fetchQueuesApi } from '../../api/queueApi';
import { QueueItem } from '../../types/Queue';
import { useNavigate } from 'react-router-dom';
import { FaUserCircle } from 'react-icons/fa';
import { callNextQueue, endQueue, callSelectedQueue, missQueue, storeQueue } from './services/CoreServices';
import CreateQueue from './services/CreateQueue';
import TransferQueue from './services/TransferQueue';
import { useDisplaySignalR } from '../../context/SignalRContextDisplay';  
import { useKioskSignalR } from '../../context/SignalRContextKiosk';
import { logoutApi} from '../../api/CredentialApi'

import 'primereact/resources/themes/lara-light-blue/theme.css';

const ServicePoint: React.FC = () => {
  const queryClient = useQueryClient();
  const navigate = useNavigate();
   const { displayHub } = useDisplaySignalR();
  const { kioskHub } = useKioskSignalR();

  const [selectedQueue, setSelectedQueue] = useState<QueueItem | null>(null);
  const [showTransferModal, setShowTransferModal] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [now, setNow] = useState(new Date());

  const queuesPerPage = 15;
  const username = localStorage.getItem('username');
  const guid = localStorage.getItem('selectedModuleGuid');

  const { data: queues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ['queues', guid],
    queryFn: () => fetchQueuesApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    retry: false,
  });

  const existingServingQueue = queues.find(q => q.statusId === 2);
  const waitingQueues = queues.filter(q => q.statusId === 1 && q.guid !== existingServingQueue?.guid);
  const displayQueues = [existingServingQueue, ...waitingQueues].filter(Boolean) as QueueItem[];

  const totalPages = Math.ceil(displayQueues.length / queuesPerPage);
  const pagedQueues = displayQueues.slice(
    (currentPage - 1) * queuesPerPage,
    currentPage * queuesPerPage
  );
  
 useEffect(() => {
  if (!displayHub || !guid) return; 

  const handleQueueCreated = (queueNumber: string) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log("Queue created:", queueNumber);
  };

  const handleQueueStatusChanged = (queueNumber: string) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log("Status changed:", queueNumber);
  };
  
  const handleQueueEnded = (queueNumber: string) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log("Queue ended:", queueNumber);
  };

  const handleQueueMissed = (queueNumber: string) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log("Queue missed:", queueNumber);
  };

  const handleQueueTransferred = (queueNumber: string) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log("Queue transferred:", queueNumber);
  };

  const handleQueueStored = (queueNumber: string) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log("Queue stored:", queueNumber);
  };

  const handleQueueReactivated = (queueNumber: string) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log("Queue reactivated:", queueNumber);
  };

  // ADD: Handle service waiting count changes from display hub
  const handleServiceWaitingNumChanged = (serviceGuid: string, waitingCount: number) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log(`Service ${serviceGuid} waiting count: ${waitingCount}`);
  };

  displayHub.on('QueueCreated', handleQueueCreated);
  displayHub.on('QueueStatusChanged', handleQueueStatusChanged);
  displayHub.on('QueueEnded', handleQueueEnded);
  displayHub.on('QueueMissed', handleQueueMissed);
  displayHub.on('QueueTransferred', handleQueueTransferred);
  displayHub.on('QueueStored', handleQueueStored);
  displayHub.on('QueueReactivated', handleQueueReactivated);
  displayHub.on('ServiceWaitingNumChanged', handleServiceWaitingNumChanged); 

  return () => {
    displayHub.off('QueueCreated', handleQueueCreated);
    displayHub.off('QueueStatusChanged', handleQueueStatusChanged);
    displayHub.off('QueueEnded', handleQueueEnded);
    displayHub.off('QueueMissed', handleQueueMissed);
    displayHub.off('QueueTransferred', handleQueueTransferred);
    displayHub.off('QueueStored', handleQueueStored);
    displayHub.off('QueueReactivated', handleQueueReactivated);
    displayHub.off('ServiceWaitingNumChanged', handleServiceWaitingNumChanged); 
  };
  
}, [displayHub, guid, queryClient]);

// UPDATED: Kiosk Hub events - now handles both kiosk queue creation and service changes
useEffect(() => {
  if (!kioskHub) return;

  const handleServiceWaitingNumChanged = (serviceGuid: string, waitingCount: number) => {
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log(`Kiosk - Service ${serviceGuid} waiting count: ${waitingCount}`);
  };

  const handleQueueCreated = (queueNumber: string, serviceGuid: string) => {
    // This fires when kiosk creates a queue
    queryClient.invalidateQueries({ queryKey: ['queues', guid] });
    console.log(`Kiosk created queue ${queueNumber} for service ${serviceGuid}`);
  };

  kioskHub.on('ServiceWaitingNumChanged', handleServiceWaitingNumChanged);
  kioskHub.on('QueueCreated', handleQueueCreated); 

  return () => {
    kioskHub.off('ServiceWaitingNumChanged', handleServiceWaitingNumChanged);
    kioskHub.off('QueueCreated', handleQueueCreated); 
  };
}, [kioskHub, guid, queryClient]);

  useEffect(() => {
    const interval = setInterval(() => setNow(new Date()), 1000);
    return () => clearInterval(interval);
  }, []);

   const handleLogout = async () => {
   
       await logoutApi();
       localStorage.clear();
       navigate('/');
   
   };

  const calculateWaitingTime = (createTime: string) => {
    const created = new Date(createTime);
    const diffMs = now.getTime() - created.getTime();
    const totalMinutes = Math.floor(diffMs / 60000);
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;
    return `${hours}h ${minutes}m`;
  };

  return (
    <div className="w-full min-h-screen bg-white p-4 font-sans">
      <header className="flex justify-between items-center mb-4">
        <h1 className="text-6xl font-bold">Service Point</h1>
        <div className="flex items-center gap-3">
          <FaUserCircle size={30} className="text-gray-800" />
          <span className="font-semibold text-lg text-gray-700">{username}</span>
          <button
            onClick={handleLogout}
            className="ml-4 px-4 py-2 bg-[#FF0008] text-white rounded hover:bg-red-700"
          >
            Logout
          </button>
        </div>
      </header>

      <div className="flex gap-4">
        <div className="w-2/3 relative pb-16">
          <table className="min-w-full border rounded overflow-hidden">
            <thead className="bg-black text-white text-left">
              <tr>
                <th className="px-5 py-3 text-xl font-bold">Queue No.</th>
                <th className="px-5 py-3 text-xl font-bold">Register Time</th>
                <th className="px-5 py-3 text-xl font-bold">Service</th>
                <th className="px-5 py-3 text-xl font-bold">Waiting Time</th>
              </tr>
            </thead>
            <tbody>
              {pagedQueues.map((q) => (
                <tr
                  key={q.guid}
                  className={`cursor-pointer border-t ${
                    q.statusId === 2
                      ? 'bg-green-200 font-bold'
                      : selectedQueue?.guid === q.guid
                      ? 'bg-yellow-400 font-bold'
                      : 'bg-gray-100'
                  }`}
                  onClick={() => setSelectedQueue(q)}
                >
                  <td className="px-4 py-2">{q.queueNumber}</td>
                  <td className="px-4 py-2">
                    {new Date(q.createTime).toLocaleTimeString([], {
                      hour: '2-digit',
                      minute: '2-digit',
                      hour12: true,
                    })}
                  </td>
                  <td className="px-4 py-2">{q.service?.name ?? '-'}</td>
                  <td className="px-4 py-2">{calculateWaitingTime(q.createTime)}</td>
                </tr>
              ))}
            </tbody>
          </table>

          <div className="absolute bottom-0 left-0 right-0 bg-white border-t px-6 py-3 flex justify-between items-center text-gray-700">
            <p>{queues.length} in queue.</p>
            <div className="flex gap-2 items-center">
              <button
                disabled={currentPage === 1}
                onClick={() => setCurrentPage(1)}
                className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50"
              >
                First
              </button>

              <button
                disabled={currentPage === 1}
                onClick={() => setCurrentPage((p) => Math.max(p - 1, 1))}
                className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50"
              >
                Prev
              </button>
              <span>
                Page <strong>{currentPage}</strong> of <strong>{totalPages}</strong>
              </span>
              <button
                disabled={currentPage === totalPages}
                onClick={() => setCurrentPage((p) => Math.min(p + 1, totalPages))}
                className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50"
              >
                Next
              </button>
              <button
                disabled={currentPage === totalPages}
                onClick={() => setCurrentPage(totalPages)}
                className="px-3 py-1 bg-gray-300 text-black rounded disabled:opacity-50"
              >
                Last
              </button>
            </div>
          </div>
        </div>



        <div className="w-1/3 space-y-4">
          <div className="border rounded p-4">
            <h3 className="font-semibold text-lg mb-2">Queue Control</h3>
            <p className="mb-4 text-sm text-gray-700">Walk-in Counter</p>
            <div className="grid grid-cols-3 gap-2">


               {/* CallNext Queue */}
             <button
                    disabled={waitingQueues.length === 0}
                    className="bg-blue-700 text-white py-3 px-3 text-sm font-semibold rounded hover:bg-blue-300 transition disabled:opacity-50"
                    onClick={async () => {
                    await callNextQueue(guid!);
                    }}
                  >
                    Next
              </button>


                {/* SelectCall Queue */}
              <button
                  disabled={waitingQueues.length === 0}
                  className="bg-blue-700 text-white py-3 px-3 text-sm font-semibold rounded hover:bg-blue-300 transition disabled:opacity-50"
                  onClick={() => {
                    if (guid && selectedQueue?.guid) {
                      callSelectedQueue(guid, selectedQueue.guid); 
                    } else {
                      alert("No queue selected or ServicePoint missing.");
                    }
                  }}
                >
                  Call
              </button>


                {/*End Queue*/}
               <button 
                disabled={!existingServingQueue}
                onClick={() =>
                  endQueue(guid)}
                className="bg-blue-700 text-white py-3 px-3 text-sm font-semibold rounded hover:bg-blue-300 transition disabled:opacity-50"
                >
                End
              </button>


              {/* Miss Queue*/}
              <button
              disabled={!existingServingQueue}
               onClick={() =>
                missQueue(guid!)}
                className="bg-blue-700 text-white py-3 px-3 text-sm font-semibold rounded hover:bg-blue-300 transition disabled:opacity-50"
                >
                Miss Queue
              </button>


              {/* Store Queue*/}
              <button
              disabled={!existingServingQueue}
               onClick={() =>
                storeQueue(guid!)}
                className="bg-blue-700 text-white py-3 px-3 text-sm font-semibold rounded hover:bg-blue-300 transition disabled:opacity-50"
                >
                Store
              </button>


              {/* Transfer Queue*/}
              <button
                 disabled={!existingServingQueue}
                onClick={() => setShowTransferModal(true)}
                className="bg-blue-700 text-white py-3 px-3 text-sm font-semibold rounded hover:bg-gray-700 transition disabled:opacity-50"
              >
                Transfer
              </button>

              
            </div>
          </div>

          <div className="border rounded p-4">
            <h3 className="text-md font-semibold mb-2">
              Queue No. <span className="font-bold ml-2">{selectedQueue?.queueNumber || '-'}</span>
            </h3>
            <div className="space-y-2">
              <div>
                <label className="block text-sm font-medium">Service</label>
                <input className="w-full border rounded px-2 py-1" value={selectedQueue?.service?.name ?? ''} readOnly />
              </div>

              <div>
                <CreateQueue/>
              </div>

            </div>
          </div>
        </div>
      </div>
        {showTransferModal && (
          <div className="fixed inset-0 bg-black bg-opacity-50 flex justify-center items-center z-50">
            <TransferQueue
              onClose={() => setShowTransferModal(false)}
            />
          </div>
        )}



    </div>

    
  );
};

export default ServicePoint;
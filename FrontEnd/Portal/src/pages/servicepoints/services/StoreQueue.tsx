import React, { useEffect, useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import {
  fetchStoredQueueListApi,
  fetchQueuesApi,
  fetchMissQueueApi,
  fetchEndedQueueApi,
} from "../../../api/queueApi";
import { QueueItem } from "../../../types/Queue";
import { useDisplaySignalR } from "../../../context/SignalRContextDisplay";
import { callSelectedQueue, reactivateQueue } from "./CoreServices";
import UserMenu from "../components/UserMenu";
import ActionSidebar from "../components/ActionSidebar";
import { useSidebarItems } from "../customHook/useSidebarItems";
import QueueTable from "../components/QueueTable";
import { QueuesPerPageSOT } from "../../../constants/pagination";
import { useUserContext } from "../../hooks/useUserContext";
import QueueDetailsCard from "../components/QueueDetialsTable";

import "primereact/resources/themes/lara-light-blue/theme.css";

const StoreQueue: React.FC = () => {
  const queryClient = useQueryClient();
  const { displayHub } = useDisplaySignalR();

  const [selectedQueue, setSelectedQueue] = useState<QueueItem | null>(null);
  const [currentPage, setCurrentPage] = useState(1);
  const { username } = useUserContext();
  const guid = localStorage.getItem("selectedModuleGuid");

  // Query for stored queues
  const { data: storedQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["storedQueues", guid],
    queryFn: () => fetchStoredQueueListApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: false,
    refetchOnReconnect: false,
    retry: false,
  });

  // Fixed query configuration to prevent duplicate calls
  const { data: queues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["queues", guid],
    queryFn: () => fetchQueuesApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: false,
    refetchOnReconnect: false,
    retry: false,
  });

  const { data: missQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["missQueues", guid],
    queryFn: () => fetchMissQueueApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: false,
    refetchOnReconnect: false,
    retry: false,
  });

  const { data: endedQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["endedQueues", guid],
    queryFn: () => fetchEndedQueueApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: false,
    refetchOnReconnect: false,
    retry: false,
  });

  // Shared invalidation function to prevent duplicate calls
  const invalidateStoredQueues = React.useCallback(
    (source: string, action: string, queueNumber?: string) => {
      console.log(
        `${source} - ${action}${queueNumber ? `: ${queueNumber}` : ""}`,
      );
      queryClient.invalidateQueries({ queryKey: ["storedQueues", guid] });
      queryClient.invalidateQueries({ queryKey: ["queues", guid] });
    },
    [queryClient, guid],
  );

  // Display Hub events
  useEffect(() => {
    if (!displayHub || !guid) return;

    const handleQueueStored = (queueNumber: string) => {
      invalidateStoredQueues("Display", "Queue stored", queueNumber);
    };

    const handleQueueReactivated = (queueNumber: string) => {
      invalidateStoredQueues("Display", "Queue reactivated", queueNumber);
    };

    const handleServiceWaitingNumChanged = (
      serviceGuid: string,
      waitingCount: number,
    ) => {
      invalidateStoredQueues(
        "Display",
        `Service ${serviceGuid} waiting count: ${waitingCount}`,
      );
    };

    displayHub.on("QueueStored", handleQueueStored);
    displayHub.on("QueueReactivated", handleQueueReactivated);
    displayHub.on("ServiceWaitingNumChanged", handleServiceWaitingNumChanged);

    return () => {
      displayHub.off("QueueStored", handleQueueStored);
      displayHub.off("QueueReactivated", handleQueueReactivated);
      displayHub.off(
        "ServiceWaitingNumChanged",
        handleServiceWaitingNumChanged,
      );
    };
  }, [displayHub, guid, invalidateStoredQueues]);

  const sidebarItems = useSidebarItems({
    queues,
    missQueues,
    storedQueues,
    endedQueues,
  });

  useEffect(() => {
    const maxPages = Math.max(
      1,
      Math.ceil(storedQueues.length / QueuesPerPageSOT),
    );
    if (currentPage > maxPages) {
      setCurrentPage(1);
    }
  }, [storedQueues.length, currentPage]);

  return (
    <div className="w-full min-h-screen bg-gray-50 flex">
      <ActionSidebar activeTab="Stored" sidebarItems={sidebarItems} />

      {/* Main Content */}
      <div className="flex-1 flex flex-col">
        {/* Header */}
        <header className="bg-white border-b border-gray-200 px-6 py-4">
          <div className="flex justify-between items-center">
            <h1 className="text-3xl font-bold">Stored Queues</h1>

            <UserMenu username={username} />
          </div>
        </header>
        {/* Content Area */}
        <div className="flex-1 p-6">
          <div className="flex gap-6 h-full">
            {/* Queue Table - Left Side - Now using reusable component */}
            <QueueTable
              queues={storedQueues}
              selectedQueue={selectedQueue}
              onQueueSelect={setSelectedQueue}
              currentPage={currentPage}
              onPageChange={setCurrentPage}
              timeField="endTime"
              tableType="stored"
            />

            {/* <QueueTable
  queues={storedQueues}
  selectedQueue={selectedQueue}
  onQueueSelect={setSelectedQueue}
  currentPage={currentPage}
  onPageChange={setCurrentPage}
  queuesPerPage={QueuesPerPageSOT}
  tableType="stored"
  calculateTimeDisplay={calculateStoredTime} // This function should use endTime
  timeField="endTime" // Specify to use endTime
/> */}
            {/* Right Panel - Queue Control */}
            <div className="w-80 space-y-6">
              {/* Queue Control Card */}
              <div className="bg-white rounded-lg border border-gray-200 p-6">
                <h3 className="font-semibold text-lg mb-2">Queue Control</h3>

                <div className="flex justify-center">
                  <button
                    disabled={!selectedQueue}
                    className="bg-primary text-white py-3 px-3 text-sm font-medium rounded-md hover:bg-hover transition-colors disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer"
                    onClick={() => {
                      if (guid && selectedQueue?.guid) {
                        reactivateQueue(guid, selectedQueue.guid);
                        callSelectedQueue(guid, selectedQueue.guid)
                        setSelectedQueue(null);
                      } else {
                        alert("No queue selected or ServicePoint missing.");
                      }
                    }}
                  >
                    Reactivate & Call Queue
                  </button>
                </div>

                {!selectedQueue && (
                  <p className="text-center text-sm text-gray-500 mt-3">
                    Select a queue to reactivate
                  </p>
                )}
              </div>

              {/* Queue Details Card */}
              {/* Queue Details Card */}
              <QueueDetailsCard
                selectedQueue={selectedQueue}
                setSelectedQueue={setSelectedQueue}
                guid={guid}
                queryKey="missQueues"
              />
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default StoreQueue;

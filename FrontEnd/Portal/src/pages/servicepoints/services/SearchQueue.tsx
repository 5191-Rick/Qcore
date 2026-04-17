import React, { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { SearchQueueApi } from "../../../api/queueApi";
import { QueueItem } from "../../../types/Queue";
import UserMenu from "../components/UserMenu";
import ActionSidebar from "../components/ActionSidebar";
import { useSidebarItems } from "../customHook/useSidebarItems";
import { useUserContext } from "../../hooks/useUserContext";
import {
  fetchQueuesApi,
  fetchMissQueueApi,
  fetchStoredQueueListApi,
  fetchEndedQueueApi,
} from "../../../api/queueApi";
import { SearchQueueRespond } from "../../../types/Queue";

const SearchQueue: React.FC = () => {
  const [queueNumber, setQueueNumber] = useState("");
  const [searchTrigger, setSearchTrigger] = useState<string | null>(null);
  const { username } = useUserContext();
  const guid = localStorage.getItem("selectedModuleGuid");

  // Queries for sidebar counts
  const { data: queues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["queues", guid],
    queryFn: () => fetchQueuesApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  const { data: missQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["missQueues", guid],
    queryFn: () => fetchMissQueueApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  const { data: storedQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["storedQueues", guid],
    queryFn: () => fetchStoredQueueListApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  const { data: endedQueues = [] } = useQuery<QueueItem[], Error>({
    queryKey: ["endedQueues", guid],
    queryFn: () => fetchEndedQueueApi(guid!),
    enabled: !!guid,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  const {
    data: searchResults = [],
    isLoading,
    error,
  } = useQuery<SearchQueueRespond[], Error>({
    queryKey: ["searchQueue", searchTrigger],
    queryFn: () => SearchQueueApi(searchTrigger!),
    enabled: !!searchTrigger,
    refetchOnWindowFocus: false,
    refetchOnMount: true,
    refetchOnReconnect: true,
    retry: true,
  });

  const sidebarItems = useSidebarItems({
    queues,
    missQueues,
    storedQueues,
    endedQueues,
  });

  const handleSearch = () => {
    if (queueNumber.trim()) {
      setSearchTrigger(queueNumber.trim());
    }
  };

  const handleKeyPress = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === "Enter") {
      handleSearch();
    }
  };

  return (
    <div className="w-full min-h-screen bg-gray-50 flex">
      <ActionSidebar activeTab="Search" sidebarItems={sidebarItems} />

      {/* Main Content */}
      <div className="flex-1 flex flex-col">
        {/* Header */}
        <header className="bg-white border-b border-gray-200 px-6 py-4">
          <div className="flex justify-between items-center">
            <h1 className="text-3xl font-bold">Search Queue</h1>
            <UserMenu username={username} />
          </div>
        </header>

        {/* Content Area */}
        <div className="flex-1 p-6">
          <div className="max-w-9xl mx-auto space-y-6">
            {/* Search Box */}
            <div className="bg-white rounded-lg border border-gray-200 p-6">
              <div className="flex gap-4 items-end">
                <div className="flex-1">
                  <label
                    htmlFor="queueNumber"
                    className="block text-2xl font-medium text-black mb-2"
                  >
                    Queue Number
                  </label>
                  <input
                    id="queueNumber"
                    type="text"
                    value={queueNumber}
                    onChange={(e) => setQueueNumber(e.target.value)}
                    onKeyPress={handleKeyPress}
                    placeholder="Enter queue number..."
                    className="w-full px-4 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-black focus:border-transparent"
                  />
                </div>
                <button
                  onClick={handleSearch}
                  disabled={!queueNumber.trim() || isLoading}
                  className="bg-primary text-white py-2 px-6 rounded-md hover:bg-hover transition-colors disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer font-medium"
                >
                  {isLoading ? "Searching..." : "Search"}
                </button>
              </div>
            </div>

            {/* Results Table */}
            <div className="bg-white rounded-lg border border-gray-200">
              {/* Table Header */}
              <div className="border-b border-gray-200 p-8">
                <div className="grid grid-cols-[1fr_1.5fr_1fr_1fr_2fr] gap-1">
                  <div className="font-semibold text-gray-900">Queue No.</div>
                  <div className="font-semibold text-gray-900">
                    Registration Time
                  </div>
                  <div className="font-semibold text-gray-900">Service</div>
                  <div className="font-semibold text-gray-900">Status</div>
                  <div className="font-semibold text-gray-900">Remarks</div>
                </div>
              </div>

              {/* Table Content */}
              <div className="p-4">
                {/* Loading State */}
                {isLoading && (
                  <div className="text-center py-8 text-gray-500">
                    Searching for queue...
                  </div>
                )}

                {/* Error State */}
                {!isLoading &&
                  !error &&
                  searchTrigger &&
                  searchResults.length === 0 && (
                    <div className="text-center py-8 text-red-600">
                      Queue not found. Please check the queue number and try
                      again.
                    </div>
                  )}

                {/* Empty State */}
                {!isLoading && !error && !searchTrigger && (
                  <div className="text-center py-8 text-gray-500">
                    Enter a queue number to search
                  </div>
                )}

                {/* Results Display*/}
                {searchResults.length > 0 && !isLoading && !error && (
                  <div className="space-y-2">
                    {searchResults.map((result, index) => (
                      <div
                        key={index}
                        className="bg-gray-50 border border-gray-200 rounded-md p-4"
                      >
                        <div className="grid grid-cols-[1fr_1.5fr_1fr_1fr_2fr] gap-1">
                          <div className="font-medium text-gray-600">
                            {result.queueNumber}
                          </div>
                          <div className="text-gray-600">
                            {new Date(result.createTime).toLocaleString([], {
                              year: "numeric",
                              month: "2-digit",
                              day: "2-digit",
                              hour: "2-digit",
                              minute: "2-digit",
                              hour12: true,
                            })}
                          </div>
                          <div className="text-gray-600">
                            {result.service?.name ?? "-"}
                          </div>
                          <div className="text-gray-600 text-lg">
                            {result.statusName || "-"}
                          </div>
                          <div className="text-gray-600 text-lg">
                            {result.remarks || "-"}
                          </div>
                        </div>
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default SearchQueue;

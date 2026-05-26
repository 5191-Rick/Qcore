import React, { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { GetQueueListApi } from "../../../api/greeterApi";
import { GreeterQueueResponse } from "../../../types/greeter";
import { Pencil, QrCode, X } from "lucide-react";
import { usePagination } from "../hooks/usePagination";
import Pagination from "../components/pagination";
import QueueDetailsModal from "../components/QueueDetailsModal";

const GreeterQueueTable: React.FC = () => {
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedQueue, setSelectedQueue] =
    useState<GreeterQueueResponse | null>(null);
  const [modalMode, setModalMode] = useState<"view" | "edit">("view");
  const [queueNumberFilter, setQueueNumberFilter] = useState("");
  const [selectedStatusFilter, setSelectedStatusFilter] = useState("All");

  // Fetch queue list using useQuery with filter parameter
  const {
    data: queues = [],
    isLoading,
    refetch,
  } = useQuery<GreeterQueueResponse[]>({
    queryKey: ["queueList", queueNumberFilter],
    queryFn: () => GetQueueListApi(queueNumberFilter),
    refetchOnWindowFocus: false,
  });

  const filteredQueues =
  selectedStatusFilter === "All"
    ? queues
    : queues.filter(
        (queue) => queue.statusName === selectedStatusFilter
      );

  const {
    currentPage,
    totalPages,
    paginatedData: paginatedQueues,
    handlePageChange,
  } = usePagination({ data: filteredQueues });

  const handleStatusFilter = (
    event: React.ChangeEvent<HTMLInputElement>
  ) => {
    setSelectedStatusFilter(event.target.value);
    handlePageChange(1);
  };

  const handleQRClick = (queue: GreeterQueueResponse) => {
    setSelectedQueue(queue);
    setModalMode("view");
    setIsModalOpen(true);
  };

  const handleEditClick = (queue: GreeterQueueResponse) => {
    setSelectedQueue(queue);
    setModalMode("edit");
    setIsModalOpen(true);
  };

  const closeModal = () => {
    setIsModalOpen(false);
    setSelectedQueue(null);
  };

  const handleSearch = () => {
    refetch();
  };

  const handleClearFilter = () => {
    setQueueNumberFilter("");
  };

  const handleKeyPress = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === "Enter") {
      handleSearch();
    }
  };

  

  return (
    <>
      {/* Filter Section */}
      <div className="px-6 py-4 border-b border-gray-200 bg-gray-50">
        <div className="flex justify-between items-center">
          <div className="flex items-center gap-4">
            <h2 className="text-sm font-semibold whitespace-nowrap">Filter:</h2>
            <div className="relative flex-1 max-w-md">
              <input
                type="int"
                placeholder="Search by queue number..."
                value={queueNumberFilter}
                onChange={(e) => setQueueNumberFilter(e.target.value)}
                onKeyPress={handleKeyPress}
                className="w-full px-4 py-2 pr-10 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-red-500 focus:border-transparent"
              />
              {queueNumberFilter && (
                <button
                  onClick={handleClearFilter}
                  className="absolute right-3 top-1/2 transform -translate-y-1/2 text-gray-400 hover:text-gray-600"
                  title="Clear filter"
                >
                  <X size={18} />
                </button>
              )}
            </div>
          </div>
          <div className="flex items-center gap-3">
            <label>
              <input
                type="radio"
                name="status"
                value="All"
                checked={selectedStatusFilter === 'All'}
                onChange={handleStatusFilter}
              /> All
            </label>
            <label>
              <input
              type="radio"
              name="status"
              value="Waiting"
              checked={selectedStatusFilter === 'Waiting'}
              onChange={handleStatusFilter}
              />  Waiting
            </label>
            <label>
              <input
              type="radio"
              name="status"
              value="Serving"
              checked={selectedStatusFilter === 'Serving'}
              onChange={handleStatusFilter}
              />  Serving
            </label>
            <label>
              <input
                type="radio"
                name="status"
                value="Ended"
                checked={selectedStatusFilter === 'Ended'}
                onChange={handleStatusFilter}
              />  Ended
            </label>
          </div>
        </div>
      </div>

      {isLoading && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">Loading...</div>
        </div>
      )}

      {!isLoading && queues.length === 0 && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">
            {queueNumberFilter
              ? "No queues found matching your search"
              : "No data found"}
          </div>
        </div>
      )}

      {!isLoading && queues.length > 0 && (
        <>
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="bg-primary border-b border-gray-200">
                  <th className="table-header-cell px-1 py-3 text-middle text-sm border-r border-gray-200">
                    Queue Number
                  </th>
                  <th className="table-header-cell px-1 py-3 text-middle text-sm border-r border-gray-200">
                    Service
                  </th>
                  <th className="table-header-cell px-1 py-3 text-middle text-sm border-r border-gray-200">
                    Status
                  </th>
                  <th className="table-header-cell px-4 py-3 text-middle text-sm border-r border-gray-200 w-20">
                    Actions
                  </th>
                </tr>
              </thead>
              <tbody>
                {paginatedQueues.map((queue, index) => (
                  <tr
                    key={queue.guid}
                    className={`border-b border-gray-200 ${
                      index % 2 === 0 ? "bg-white" : "bg-gray-100"
                    } hover:bg-gray-100`}
                  >
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {queue.queueNumber}
                    </td>
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {queue.service?.name || queue.servicePointName || "N/A"}
                    </td>

                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      <span
                        className={`inline-flex items-center px-2 py-1 rounded text-xs font-medium ${
                          queue.statusName === "Waiting"
                            ? "bg-yellow-100 text-yellow-700"
                            : queue.statusName === "Serving"
                              ? "bg-green-100 text-green-700"
                              : queue.statusName === "Ended"
                                ? "bg-gray-100 text-gray-700"
                                : "bg-blue-100 text-blue-700"
                        }`}
                      >
                        {queue.statusName}
                      </span>
                    </td>
                    <td className="px-6 py-4">
                      <div className="p-0.5 flex items-center justify-center gap-x-0.5">
                        <button
                          onClick={() => handleQRClick(queue)}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="View QR Code"
                        >
                          <QrCode size={18} />
                        </button>
                        <button
                          onClick={() => handleEditClick(queue)}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="Edit Remarks"
                        >
                          <Pencil size={18} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <Pagination
            currentPage={currentPage}
            totalPages={totalPages}
            totalItems={filteredQueues.length}
            itemLabel="queues"
            onPageChange={handlePageChange}
          />
        </>
      )}

      {/* Queue Details Modal */}
      <QueueDetailsModal
        selectedQueue={selectedQueue}
        isOpen={isModalOpen}
        onClose={closeModal}
        mode={modalMode}
      />
    </>
  );
};

export default GreeterQueueTable;

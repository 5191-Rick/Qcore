import React, { useState, useEffect } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { toast } from "react-toastify";
import { QueueItem } from "../../../types/Queue";
import { EditRemarkApi } from "../../../api/queueApi";

interface QueueDetailsCardProps {
  selectedQueue: QueueItem | null;
  setSelectedQueue: (queue: QueueItem | null) => void;
  guid: string | null;
  queryKey: string; // 'queues', 'missQueues', 'storedQueues', or 'endedQueues'
}

const QueueDetailsCard: React.FC<QueueDetailsCardProps> = ({
  selectedQueue,
  setSelectedQueue,
  guid,
  queryKey,
}) => {
  const queryClient = useQueryClient();
  const [remarks, setRemarks] = useState("");
  const [isUpdatingRemarks, setIsUpdatingRemarks] = useState(false);

  // Sync remarks when selectedQueue changes
  useEffect(() => {
    if (selectedQueue?.remarks) {
      setRemarks(selectedQueue.remarks);
    } else {
      setRemarks("");
    }
  }, [selectedQueue]);

  const handleEditRemarks = async () => {
    if (!selectedQueue?.guid || !guid) {
      toast.error("Please select a queue first");
      return;
    }

    setIsUpdatingRemarks(true);

    try {
      const updatedQueue = await EditRemarkApi(
        guid,
        selectedQueue.guid,
        remarks,
      );

      toast.success(`Queue ${updatedQueue.queueNumber} remarks updated`, {
        autoClose: 2000,
      });

      if (selectedQueue) {
        setSelectedQueue({
          ...selectedQueue,
          remarks: remarks,
        });
      }
      queryClient.invalidateQueries({ queryKey: [queryKey, guid] });
    } catch (error) {
      console.error("Error updating remarks:", error);
      toast.error("Failed to update remarks");
    } finally {
      setIsUpdatingRemarks(false);
    }
  };

  return (
    <div className="bg-white rounded-lg border border-gray-200 p-6">
      <h3 className="font-semibold text-lg mb-4">
        Queue No.{" "}
        <span className="font-bold">{selectedQueue?.queueNumber || "-"}</span>
      </h3>

      <div className="space-y-4">
        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Service
          </label>
          <input
            className="w-full border border-gray-300 rounded-md px-3 py-2 bg-gray-50"
            value={selectedQueue?.service?.name ?? ""}
            readOnly
          />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            Remarks
          </label>
          <textarea
            className={`w-full border border-gray-300 rounded-md px-3 py-2 resize-y max-h-[200px] ${!selectedQueue ? "bg-gray-100" : ""}`}
            value={remarks}
            onChange={(e) => setRemarks(e.target.value)}
            placeholder="Enter remarks here..."
            disabled={!selectedQueue}
          />
        </div>

        <div>
          <button
            onClick={handleEditRemarks}
            disabled={isUpdatingRemarks || !selectedQueue}
            className="w-full bg-primary hover:bg-hover disabled:opacity-30 ||  text-white font-medium py-2 px-4 rounded-md transition-colors cursor-pointer"
          >
            {isUpdatingRemarks ? "Updating..." : "Update Remarks"}
          </button>
        </div>
      </div>
    </div>
  );
};

export default QueueDetailsCard;

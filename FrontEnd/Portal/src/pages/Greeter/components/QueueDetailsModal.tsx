import React, { useState, useEffect } from "react";
import { useQueryClient } from "@tanstack/react-query";
import { toast } from "react-toastify";
import { QRCodeSVG } from "qrcode.react";
import { GreeterQueueResponse } from "../../../types/greeter";
import { GreeterEditQueueRemarksApi } from "../../../api/greeterApi";
import { EditRemarksRequest } from "../../../types/greeter";
import { config } from "../../../config";
import { reactivateQueue } from "../../servicepoints/services/CoreServices";


interface QueueDetailsModalProps {
  selectedQueue: GreeterQueueResponse | null;
  isOpen: boolean;
  onClose: () => void;
  mode: "view" | "edit";
}

const QueueDetailsModal: React.FC<QueueDetailsModalProps> = ({
  selectedQueue,
  isOpen,
  onClose,
  mode,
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
    if (!selectedQueue?.guid) {
      toast.error("Please select a queue first");
      return;
    }

    setIsUpdatingRemarks(true);

    try {
      const request: EditRemarksRequest = {
        queueGuid: selectedQueue.guid,
        remarks: remarks,
      };

      const updatedQueue = await GreeterEditQueueRemarksApi(request);

      toast.success(`Queue ${updatedQueue.queueNumber} remarks updated`, {
        autoClose: 2000,
      });

      // Invalidate the queue list to refresh data
      queryClient.invalidateQueries({ queryKey: ["queueList"] });

      onClose();
    } catch (error) {
      console.error("Error updating remarks:", error);
      toast.error("Failed to update remarks");
    } finally {
      setIsUpdatingRemarks(false);
    }
  };

  const reactivateQueueGreeter = async () => {
    const guid = localStorage.getItem("selectedModuleGuid");

    if (!selectedQueue?.guid) {
      toast.error("Please select a queue first");
      return;
    }

    try {
      reactivateQueue(guid,selectedQueue.guid)
      toast.success(`Queue ${selectedQueue.queueNumber} remarks updated`, {
        autoClose: 2000,
      });

      // Invalidate the queue list to refresh data
      queryClient.invalidateQueries({ queryKey: ["queueList"] });

      onClose();
    } catch (error) {
      console.error("Error updating remarks:", error);
      toast.error("Failed to update remarks");
    } finally {
      setIsUpdatingRemarks(false);
    }
  };

  if (!isOpen || !selectedQueue) return null;

  return (
    <div className="fixed inset-0 bg-white bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl max-w-2xl w-full mx-4 max-h-[90vh] overflow-hidden flex flex-col">
        {/* Header */}
        <div className="bg-primary flex items-center justify-between px-6 py-4 border-b border-gray-200">
          <h2 className="text-xl font-semibold text-white">
            {mode === "edit" ? "Edit Queue Remarks" : "Queue Details"}
          </h2>
          <button
            onClick={onClose}
            className="text-white hover:text-gray-200 transition-colors cursor-pointer text-2xl"
          >
            ✕
          </button>
        </div>

        {/* Content */}
        <div className="px-6 py-6 overflow-y-auto flex-1">
          {/* Queue Number - Large Display */}
          <div className="text-black rounded-lg p-2 text-center mb-2">
            <p className="text-sm font-medium opacity-90 mb-1">QUEUE NUMBER</p>
            <h1 className="text-6xl font-bold tracking-wider">
              {selectedQueue.queueNumber}
            </h1>
          </div>

          {/* QR Code Section (only shown in view mode) */}
          {mode === "view" && (
            <>
              {selectedQueue.remarks && (
                <div className="mb-6 py-2 border-b border-gray-200">
                  <span className="text-sm font-medium text-gray-700">
                    Remarks:
                  </span>
                  <p className="text-sm font-semibold text-gray-900 mt-1">
                    {selectedQueue.remarks}
                  </p>
                </div>
              )}

              <div className="bg-gray-50 rounded-lg p-6 text-center border border-gray-200">
                <p className="text-sm font-semibold text-gray-700 mb-4">
                  Scan to view your queue status
                </p>
                <div className="flex justify-center">
                  <QRCodeSVG
                    value={`${config.eKioskUrl}/eticketGreeter?queueGuid=${selectedQueue.guid}`}
                    size={256}
                    level="H"
                  />
                </div>

                {/* <div className="mt-4">
                  <p className="text-xs font-medium text-gray-600 mb-2">QR URL:</p>
                  <div className="flex items-center gap-2 bg-white border border-gray-300 rounded-md p-3">
                    <input
                      type="text"
                      value={`${config.eKioskUrl}/eticketGreeter?queueGuid=${selectedQueue.guid}`}
                      readOnly
                      className="flex-1 text-sm text-gray-700 bg-transparent outline-none"
                    />
                  </div>
                </div> */}
              </div>
            </>
          )}

          {/* Queue Details */}
          <div className="space-y-3 mb-6">
            <div className="flex justify-between py-2 border-b border-gray-200">
              <span className="text-sm font-medium text-gray-700">Status:</span>
              <span className="text-sm font-semibold text-gray-900">
                {selectedQueue.statusName}
              </span>
            </div>
            <div className="flex justify-between py-2 border-b border-gray-200">
              <span className="text-sm font-medium text-gray-700">
                Service Point:
              </span>
              <span className="text-sm font-semibold text-gray-900">
                {selectedQueue.servicePointName || "N/A"}
              </span>
            </div>
            <div className="flex justify-between py-2 border-b border-gray-200">
              <span className="text-sm font-medium text-gray-700">
                Created:
              </span>
              <span className="text-sm font-semibold text-gray-900">
                {new Date(selectedQueue.createTime).toLocaleString()}
              </span>
            </div>
          </div>

          {/* Edit Remarks Section (only shown in edit mode) */}
          {mode === "edit" && (
            <div className="bg-gray-50 rounded-lg p-4 border border-gray-200">
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Edit Remarks
              </label>
              <textarea
                className="w-full border border-gray-300 rounded-md px-3 py-2 resize-y max-h-[200px]"
                rows={4}
                value={remarks}
                onChange={(e) => setRemarks(e.target.value)}
                placeholder="Enter remarks here..."
              />
            </div>
          )}
        </div>

        {/* Footer */}
        <div className="flex items-center justify-between gap-3 px-6 py-4 bg-gray-50 border-t border-gray-200">
          
          {/* Left Side */}
          <div>
            {selectedQueue.statusName === "Missed" && (
              <button
                onClick={reactivateQueueGreeter}
                className="px-4 py-2 text-white bg-red-600 rounded hover:bg-red-700 transition-colors cursor-pointer"
              >
                Reactivate Queue
              </button>
            )}
          </div>

          {/* Right Side */}
          <div className="flex items-center justify-center gap-3">
            {mode === "edit" ? (
              <>
                <button
                  onClick={onClose}
                  className="px-4 py-2 text-gray-700 bg-gray-200 rounded hover:bg-gray-300 transition-colors cursor-pointer"
                >
                  Cancel
                </button>

                <button
                  onClick={handleEditRemarks}
                  disabled={isUpdatingRemarks}
                  className="px-4 py-2 text-white bg-primary rounded hover:bg-blue-800 disabled:opacity-50 disabled:cursor-not-allowed transition-colors cursor-pointer"
                >
                  {isUpdatingRemarks ? "Updating..." : "Update Remarks"}
                </button>
              </>
            ) : (
              <button
                onClick={onClose}
                className="px-4 py-2 text-white bg-primary rounded hover:bg-hover transition-colors cursor-pointer"
              >
                Close
              </button>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default QueueDetailsModal;

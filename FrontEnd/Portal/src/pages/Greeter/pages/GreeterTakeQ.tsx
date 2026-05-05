import React, { useState } from "react";
import { useQuery } from "@tanstack/react-query";
import {
  GreeterCreateQueueApi,
  GetServiceListApi,
} from "../../../api/greeterApi";
import { GreeterQueueResponse } from "../../../types/greeter";
import { QRCodeSVG } from "qrcode.react";
import { config } from "../../../config";

interface ServiceOption {
  guid: string;
  name: string;
  queuePrefix?: string;
  queueStartRange?: string;
  queueEndRange?: string;
}

const GreeterTakeQ: React.FC = () => {
  const [selectedServiceGuid, setSelectedServiceGuid] = useState("");
  const [remarks, setRemarks] = useState("");
  const [isCreatingQueue, setIsCreatingQueue] = useState(false);
  const [showQRModal, setShowQRModal] = useState(false);
  const [createdQueue, setCreatedQueue] = useState<GreeterQueueResponse | null>(
    null,
  );

  const { data: services = [], isLoading: loadingServices } = useQuery<
    ServiceOption[]
  >({
    queryKey: ["services"],
    queryFn: GetServiceListApi,
    refetchOnWindowFocus: false,
  });

  // Handle queue creation
  const handleCreateQueue = async () => {
    if (!selectedServiceGuid) {
      alert("Please select a service");
      return;
    }

    setIsCreatingQueue(true);

    try {
      const requestBody = {
        serviceGuid: selectedServiceGuid,
        remarks: remarks,
      };

      const newQueue = await GreeterCreateQueueApi(requestBody);

      // Show modal with queue details and QR code
      setCreatedQueue(newQueue);
      setShowQRModal(true);

      // Reset form after successful creation
      setSelectedServiceGuid("");
      setRemarks("");
    } catch (error) {
      console.error("Error creating queue:", error);
      alert("Failed to create queue. Please try again.");
    } finally {
      setIsCreatingQueue(false);
    }
  };

  const closeModal = () => {
    setShowQRModal(false);
    setCreatedQueue(null);
  };

  return (
    <>
      <div className="bg-white rounded-lg border border-gray-200 p-6 h-full">
        <div className="space-y-4">
          {/* Service Dropdown */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Service
            </label>
            <select
              value={selectedServiceGuid}
              onChange={(e) => setSelectedServiceGuid(e.target.value)}
              className="w-full border border-gray-300 rounded-md px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-pointer"
              disabled={loadingServices}
            >
              <option value="" className="cursor-pointer">
                {loadingServices
                  ? "Loading services..."
                  : "-- Select Service --"}
              </option>
              {services.map((service) => (
                <option
                  key={service.guid}
                  value={service.guid}
                  className="cursor-pointer"
                >
                  {service.name}
                </option>
              ))}
            </select>
          </div>

          {/* Remarks Textarea */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Remarks
            </label>
            <textarea
              className="w-full border border-gray-300 rounded-md px-3 py-2 resize-none focus:outline-none focus:ring-2 focus:ring-blue-500"
              rows={3}
              value={remarks}
              onChange={(e) => setRemarks(e.target.value)}
              placeholder="Enter remarks here... (optional)"
            />
          </div>

          {/* Submit Button */}
          <div>
            <button
              onClick={handleCreateQueue}
              disabled={
                isCreatingQueue || loadingServices || !selectedServiceGuid
              }
              className="w-full bg-primary hover:bg-hover disabled:opacity-30 disabled:cursor-not-allowed text-white font-medium py-3 px-4 rounded-md transition-colors cursor-pointer"
            >
              {isCreatingQueue ? "Creating Queue..." : "Submit"}
            </button>
          </div>
        </div>
      </div>

      {/* QR Code Modal Popup */}
      {showQRModal && createdQueue && (
        <div className="fixed inset-0 bg-white bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white rounded-lg shadow-xl max-w-2xl w-full mx-4 max-h-[90vh] overflow-hidden flex flex-col">
            {/* Header */}
            <div className="bg-primary flex items-center justify-between px-6 py-4 border-b border-gray-200">
              <h2 className="text-xl font-semibold text-white">
                Queue Created Successfully!
              </h2>
              <button
                onClick={closeModal}
                className="text-white hover:text-gray-200 transition-colors cursor-pointer text-2xl"
              >
                ✕
              </button>
            </div>

            {/* Content */}
            <div className="px-2 py-1 overflow-y-auto flex-1">
              {/* Queue Number - Large Display */}
              <div className="text-black rounded-lg p-2 text-center mb-2">
                <p className="text-sm font-medium opacity-90 mb-1">
                  QUEUE NUMBER
                </p>
                <h1 className="text-6xl font-bold tracking-wider">
                  {createdQueue.queueNumber}
                </h1>
              </div>

              {/* QR Code Section */}
              <div className="bg-gray-50 rounded-lg p-6 text-center border border-gray-200">
                <p className="text-sm font-semibold text-gray-700 mb-4">
                  Scan to view your queue status
                </p>
                <div className="flex justify-center">
                  <QRCodeSVG
                    value={`${config.eKioskUrl}/eticketGreeter?queueGuid=${createdQueue.guid}`}
                    size={256}
                    level="H"
                  />
                </div>
                {/* <div className="mt-4">
                  <p className="text-xs font-medium text-gray-600 mb-2">QR URL:</p>
                  <div className="flex items-center gap-2 bg-white border border-gray-300 rounded-md p-3">
                    <input
                      type="text"
                     value={`${config.eKioskUrl}/eticketGreeter?queueGuid=${createdQueue.guid}`}
                      readOnly
                      className="flex-1 text-sm text-gray-700 bg-transparent outline-none"
                    />
                  </div>
                </div> */}
              </div>

              {/* Queue Details */}
              <div className="space-y-1 mb-3">
                <div className="flex justify-between py-2 border-b border-gray-200">
                  <span className="text-sm font-medium text-gray-700">
                    Status:
                  </span>
                  <span className="text-sm font-semibold text-gray-900">
                    {createdQueue.statusName}
                  </span>
                </div>
                <div className="flex justify-between py-2 border-b border-gray-200">
                  <span className="text-sm font-medium text-gray-700">
                    Services:
                  </span>
                  <span className="text-sm font-semibold text-gray-900">
                    {createdQueue.service.name}
                  </span>
                </div>
                <div className="flex justify-between py-2 border-b border-gray-200">
                  <span className="text-sm font-medium text-gray-700">
                    Created:
                  </span>
                  <span className="text-sm font-semibold text-gray-900">
                    {new Date(createdQueue.createTime).toLocaleString()}
                  </span>
                </div>
                {createdQueue.remarks && (
                  <div className="flex justify-between py-2 border-b border-gray-200">
                    <span className="text-sm font-medium text-gray-700">
                      Remarks:
                    </span>
                    <span className="text-sm font-semibold text-gray-900">
                      {createdQueue.remarks}
                    </span>
                  </div>
                )}
              </div>
            </div>
          </div>
        </div>
      )}
    </>
  );
};

export default GreeterTakeQ;

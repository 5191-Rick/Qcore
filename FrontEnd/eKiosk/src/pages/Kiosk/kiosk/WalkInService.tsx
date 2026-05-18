// pages/Kiosk/WalkInService.tsx
import React, { useRef } from "react";
import { useNavigate } from "react-router-dom";
import { useQuery, useMutation } from "@tanstack/react-query";
import { fetchKiosk, KioskCreateQueueApi } from "../../../api/kioskApi";
import { KioskService, KioskCreate } from "../../../types/Queue";
import TicketTemplate from "./TicketTemplate";
import { useKioskTimer } from "../../../utils/useKioskTimer";

const serviceIcons: Record<string, string> = {
  Deposit: "💰",
  Enquiry: "❓",
  Default: "🏷️",
};

// Interface for the create queue request parameters
interface CreateQueueParams {
  kioskId: string;
  serviceId: string;
}

const WalkInService: React.FC = () => {
  const navigate = useNavigate();
  const ticketRef = useRef<HTMLDivElement>(null);
  useKioskTimer(10000);

  const selectedKioskData = localStorage.getItem("selectedKiosk");
  const selectedKiosk = selectedKioskData
    ? JSON.parse(selectedKioskData)
    : null;

  const selectedKioskId = selectedKiosk?.guid;

  // Query to get services for the selected kiosk using your existing fetchKiosk API
  const {
    data: serviceData,
    isLoading,
    isError,
    error,
  } = useQuery<KioskService | KioskService[]>({
    queryKey: ["kiosk-services", selectedKioskId],
    queryFn: () => fetchKiosk(selectedKioskId!),
    enabled: !!selectedKioskId,
  });

  // Normalize the data to always be an array
  const services: KioskService[] = serviceData
    ? Array.isArray(serviceData)
      ? serviceData
      : [serviceData]
    : [];

  const mutation = useMutation<KioskCreate, Error, CreateQueueParams>({
    mutationFn: (params: CreateQueueParams) =>
      KioskCreateQueueApi(params.kioskId, params.serviceId),
    onSuccess: (queueData) => {
      // Print ticket before navigating
      if (ticketRef.current) {
        const printWindow = window.open("", "_blank");
        if (printWindow) {
          printWindow.document.write(`
            <html>
              <head>
                <title>Queue Ticket</title>
                <style>
                  body { margin: 0; padding: 20px; font-family: monospace; }
                  .ticket { width: 300px; margin: 0 auto; }
                </style>
              </head>
              <body>
                <div class="ticket">${ticketRef.current.innerHTML}</div>
              </body>
            </html>
          `);
          printWindow.document.close();
          printWindow.print();
          printWindow.close();
        }
      }
      navigate("/kioskHome/WalkInService/CreateQueuePage", {
        state: {
          queue: queueData,
          service: queueData.service,
        },
      });
    },
    onError: (error) => {
      console.error("Failed to create queue:", error);
    },
  });

  const handleBackToHome = () => {
    navigate("/kioskHome");
  };

  const handleBackToKioskSelect = () => {
    // Clear selected kiosk and go back to selection
    localStorage.removeItem("selectedKiosk");
    navigate("/kioskSelect");
  };

  const handleServiceSelect = (serviceGuid: string) => {
    if (!selectedKioskId) {
      console.error("No kiosk selected");
      return;
    }

    mutation.mutate({
      kioskId: selectedKioskId,
      serviceId: serviceGuid,
    });
  };

  // Handle case where kiosk is not selected
  if (!selectedKiosk || !selectedKioskId) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50 p-6">
        <div className="bg-red-50 border border-red-200 rounded-lg p-6 max-w-md text-center">
          <h2 className="text-xl font-semibold text-red-800 mb-2">
            No Kiosk Selected
          </h2>
          <p className="text-red-600 mb-4">
            Please select a kiosk to continue.
          </p>
          <button
            onClick={handleBackToKioskSelect}
            className="bg-blue-500 hover:bg-hover text-white px-4 py-2 rounded-lg font-medium"
          >
            Select Kiosk
          </button>
        </div>
      </div>
    );
  }

  if (isLoading) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50">
        <div className="animate-spin rounded-full h-16 w-16 border-b-2 border-blue-500 mb-4"></div>
        <p className="text-xl text-gray-600">Loading services...</p>
      </div>
    );
  }

  if (isError) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50 p-6">
        <div className="bg-red-50 border border-red-200 rounded-lg p-6 max-w-md text-center">
          <h2 className="text-xl font-semibold text-red-800 mb-2">
            Unable to Load Services
          </h2>
          <p className="text-red-600 mb-4">
            {error?.message ||
              "Failed to load services for this kiosk. Please try again."}
          </p>
          <div className="flex gap-3 justify-center">
            <button
              onClick={() => window.location.reload()}
              className="bg-red-500 hover:bg-red-600 text-white px-4 py-2 rounded-lg font-medium"
            >
              Retry
            </button>
            <button
              onClick={handleBackToHome}
              className="bg-gray-500 hover:bg-gray-600 text-white px-4 py-2 rounded-lg font-medium"
            >
              Back to Home
            </button>
          </div>
        </div>
      </div>
    );
  }

  if (!services || services.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50 p-6">
        <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-6 max-w-md text-center">
          <h2 className="text-xl font-semibold text-yellow-800 mb-2">
            No Services Available
          </h2>
          <p className="text-yellow-600 mb-4">
            This kiosk currently has no services available for walk-in.
          </p>
          <button
            onClick={handleBackToHome}
            className="bg-blue-500 hover:bg-hover text-white px-4 py-2 rounded-lg font-medium"
          >
            Back to Home
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="flex flex-col items-center min-h-screen bg-gray-50 p-6">
      {/* Header with back button and kiosk name */}
      <div className="w-full max-w-4xl mb-6">
        <button
          onClick={handleBackToHome}
          className="flex items-center text-blue-600 hover:text-blue-800 font-medium text-lg transition-colors"
          disabled={mutation.isPending}
        >
          <svg
            className="w-5 h-5 mr-2"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={2}
              d="M15 19l-7-7 7-7"
            />
          </svg>
          Back to Home
        </button>
        <div className="flex items-center justify-between mt-2"></div>
      </div>

      {/* Title */}
      <h1 className="text-3xl font-bold mb-8 text-gray-800 text-center">
        Select a Service
      </h1>

      {/* Service selection list */}
      <div className="flex flex-col gap-4 w-full max-w-2xl">
        {services.map((service) => (
          <button
            key={service.guid}
            onClick={() => handleServiceSelect(service.guid)}
            disabled={mutation.isPending}
            className={`
              flex flex-col items-center justify-center p-7 bg-white shadow-lg rounded-xl text-xl font-semibold text-gray-700 border-2 border-gray-200 hover:border-blue-500 hover:shadow-xl transition-all duration-200 transform hover:scale-[1.02] disabled:opacity-50 disabled:cursor-not-allowed ${
                mutation.isPending ? "animate-pulse" : ""
              } w-full h-32
            `}
          >
            <div className="flex items-center justify-between w-full">
              <div className="flex items-center">
                <div className="text-2xl mr-4">
                  {serviceIcons[service.name] || serviceIcons.Default}
                </div>
                <span>
                  {mutation.isPending ? "Creating Queue..." : service.name}
                </span>
              </div>
            </div>
          </button>
        ))}
      </div>

      {/* Hidden ticket template for printing */}
      {mutation.data && (
        <div style={{ position: "absolute", left: "-9999px", top: "-9999px" }}>
          <TicketTemplate
            ref={ticketRef}
            serviceName={mutation.data.service.name}
            queueNumber={mutation.data.queueNumber}
            registeredAt={new Date(mutation.data.createTime).toLocaleString()}
          />
        </div>
      )}

      {/* Loading overlay when creating queue */}
      {mutation.isPending && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
          <div className="bg-white p-6 rounded-lg shadow-xl text-center">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-500 mx-auto mb-4"></div>
            <p className="text-lg font-medium text-gray-700">
              Creating your queue number...
            </p>
          </div>
        </div>
      )}

      {/* Error display for mutation */}
      {mutation.isError && (
        <div className="fixed bottom-6 left-6 right-6 bg-red-50 border border-red-200 rounded-lg p-4 shadow-lg">
          <div className="flex items-center">
            <div className="text-red-500 mr-3">❌</div>
            <div>
              <p className="text-red-800 font-medium">Failed to create queue</p>
              <p className="text-red-600 text-sm">
                {mutation.error?.message || "Please try again"}
              </p>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default WalkInService;

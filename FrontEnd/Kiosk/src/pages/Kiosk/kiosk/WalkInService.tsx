// pages/Kiosk/kiosk/WalkInService.tsx
import React, { useRef, useState, useEffect } from "react";
import { useNavigate, useLocation } from "react-router-dom";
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
  const location = useLocation();
  const ticketRef = useRef<HTMLDivElement>(null);
  const [printData, setPrintData] = useState<KioskCreate | null>(null);
  const isPrintingRef = useRef(false);

  useKioskTimer(10000);

  /* const selectedKioskData = localStorage.getItem('selectedKiosk');
  const selectedKiosk = selectedKioskData ? JSON.parse(selectedKioskData) : null;
  const selectedKioskId = selectedKiosk?.guid; */
  const kioskFromState = location.state?.kiosk;

  const selectedKioskData = localStorage.getItem('selectedKiosk');

  const selectedKiosk =
    kioskFromState ||
    (selectedKioskData ? JSON.parse(selectedKioskData) : null);

  const selectedKioskId = selectedKiosk?.guid;
  console.log("selectedKiosk:", selectedKiosk);

  // Query to get services for the selected kiosk using your existing fetchKiosk API
  const { data: serviceData, isLoading, isError, error } = useQuery<KioskService | KioskService[]>({
    queryKey: ["kiosk-services", selectedKioskId],
    queryFn: () => fetchKiosk(selectedKioskId!),
    enabled: !!selectedKioskId,
  });

  useEffect(() => {
    if (!printData || !ticketRef.current || isPrintingRef.current) return;

    isPrintingRef.current = true;
    const printContent = ticketRef.current.innerHTML;

    const iframe = document.createElement("iframe");
    iframe.style.position = "fixed";
    iframe.style.right = "100%";
    iframe.style.bottom = "100%";
    iframe.style.width = "0";
    iframe.style.height = "0";
    iframe.style.border = "0";

    document.body.appendChild(iframe);

    const doc = iframe.contentDocument || iframe.contentWindow?.document;

    if (doc) {
      doc.open();

      const styles = Array.from(
        document.querySelectorAll("style, link[rel='stylesheet']")
      ).map((style) => style.outerHTML).join(""); //to include all styling.

      doc.write(`
      <html>
        <head>
          <title>Print</title>
          ${styles}
          <style>
            @page {
              margin: 0;
              size: 80mm auto;
            }

            body {
              margin: 0;
              padding: 0;
              width: 80mm;
              -webkit-print-color-adjust: exact;
            }

            .ticket {
              width: 80mm;
              text-align: center;
              page-break-after: always;
            }
          </style>
        </head>
        <body>
          <div class="ticket">
            ${printContent}
          </div>
        </body>
      </html>
      `);

      doc.close();

      iframe.onload = () => {
        if (!isPrintingRef.current) return;

        try {
          iframe.contentWindow?.focus();
          iframe.contentWindow?.print();
        } catch (e) {
          console.error("Print error:", e);
        }

        // Cleanup after short delay
        setTimeout(() => {
          if (!isPrintingRef.current) return;

          isPrintingRef.current = false;

          document.body.removeChild(iframe);

          navigate("/create", {
            state: {
              queue: printData,
              service: printData.service,
            },
          });

          setPrintData(null);
        }, 500);
      };

      setTimeout(() => {
        if (!isPrintingRef.current) return;

        if (isPrintingRef.current) {
          console.warn("Fallback cleanup triggered");
          isPrintingRef.current = false;
          try {
            if (document.body.contains(iframe)) {
              document.body.removeChild(iframe);
            }
          } catch {}

          navigate("/create", {
            state: {
              queue: printData,
              service: printData.service,
            },
          });

          setPrintData(null);
        }
      }, 3000);

    }
  }, [printData, navigate]);

  // Normalize the data to always be an array
  const services: KioskService[] = serviceData
    ? Array.isArray(serviceData)
      ? serviceData
      : [serviceData]
    : [];

  const mutation = useMutation<KioskCreate, Error, CreateQueueParams>({
    mutationFn: (params: CreateQueueParams) => KioskCreateQueueApi(params.kioskId, params.serviceId),
    onSuccess: (queueData) => {
      // Save data → triggers TicketTemplate render
      setPrintData(queueData);
    },
    onError: (error) => {
      console.error('Failed to create queue:', error);
    }
  });

  /* const handleBackToHome = () => {
    navigate("/kioskHome");
  }; */

  const handleBackToKioskSelect = () => {
    // Clear selected kiosk and go back to selection
    localStorage.removeItem('selectedKiosk');
    navigate("/kioskSelect");
  };

  const handleServiceSelect = (serviceGuid: string) => {
    if (!selectedKioskId) {
      console.error('No kiosk selected');
      return;
    }

    mutation.mutate({
      kioskId: selectedKioskId,
      serviceId: serviceGuid
    });
  };

  // Handle case where kiosk is not selected  
  if (!selectedKiosk || !selectedKioskId) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen p-6">
        <div className="bg-red-50 border border-red-200 rounded-lg p-6 max-w-md text-center">
          <h2 className="text-xl font-semibold text-red-800 mb-2">
            No Kiosk Selected
          </h2>
          <p className="text-red-600 mb-4">
            Please select a kiosk to continue.
          </p>
          <button
            onClick={handleBackToKioskSelect}
            className="bg-blue-500 hover:bg-blue-600 text-white px-4 py-2 rounded-lg font-medium"
          >
            Select Kiosk
          </button>
        </div>
      </div>
    );
  }

  if (isLoading) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen">
        <div className="animate-spin rounded-full h-16 w-16 border-b-2 border-blue-500 mb-4"></div>
        <p className="text-xl text-gray-600">Loading services...</p>
      </div>
    );
  }

  if (isError) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen p-6">
        <div className="bg-red-50 border border-red-200 rounded-lg p-6 max-w-md text-center">
          <h2 className="text-xl font-semibold text-red-800 mb-2">
            Unable to Load Services
          </h2>
          <p className="text-red-600 mb-4">
            {error?.message || "Failed to load services for this kiosk. Please try again."}
          </p>
          <div className="flex gap-3 justify-center">
            <button
              onClick={() => window.location.reload()}
              className="bg-red-500 hover:bg-red-600 text-white px-4 py-2 rounded-lg font-medium"
            >
              Retry
            </button>
            {/* <button
              onClick={handleBackToHome}
              className="bg-gray-500 hover:bg-gray-600 text-white px-4 py-2 rounded-lg font-medium"
            >
              Back to Home
            </button> */}
          </div>
        </div>
      </div>
    );
  }

  if (!services || services.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center min-h-screen p-6">
        <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-6 max-w-md text-center">
          <h2 className="text-xl font-semibold text-yellow-800 mb-2">
            No Services Available
          </h2>
          <p className="text-yellow-600 mb-4">
            This kiosk currently has no services available for walk-in.
          </p>
          {/* <button
            onClick={handleBackToHome}
            className="bg-blue-500 hover:bg-blue-600 text-white px-4 py-2 rounded-lg font-medium"
          >
            Back to Home
          </button> */}
        </div>
      </div>
    );
  }

  return (
    <div className="flex flex-col items-center h-screen overflow-hidden p-2">
      {/* Header with back button and kiosk name */}
      <div className="w-full max-w-4xl mb-2">
        {/* <button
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
        </button> */}
        <div className="flex items-center justify-between mt-2">

        </div>
      </div>

      {/* Title */}
      <h1 className="text-3xl font-bold mb-6 text-gray-800 text-center text-inner-shadow">
        Select a service to get queue
      </h1>

      {/* Scroll hint */}
      {services.length > 4 && (
        <div className="text-sm text-gray-500 mb-2 animate-bounce">
          ⬇ Scroll for more
        </div>
      )}

      {/* Service selection list */}
      <div className="flex-1 w-full flex justify-center overflow-hidden">
        <div className="flex flex-col gap-4 w-full max-w-2xl overflow-y-auto scroll-smooth px-4 py-4 h-full">

          {services.map((service) => (
            <button
              key={service.guid}
              onClick={() => handleServiceSelect(service.guid)}
              disabled={mutation.isPending}
              className={`
              kiosk-button flex flex-col items-center justify-center p-7 bg-white shadow-lg rounded-xl text-xl font-semibold text-gray-700 border-2 border-gray-200 hover:border-blue-500 hover:shadow-xl transition-all duration-200 transform hover:scale-[1.02] cursor-pointer disabled:opacity-50 disabled:cursor-not-allowed ${mutation.isPending ? 'animate-pulse' : ''
                } w-full h-32
            `}
            >
              <div className="flex items-center justify-between w-full">
                <div className="flex items-center">
                  <div className="text-2xl mr-4 text-inner-shadow">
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

      </div>


      {/* Hidden ticket template for printing */}
      {printData && (
        <div style={{ position: 'absolute', left: '-9999px', top: '-9999px' }}>
          <TicketTemplate
            ref={ticketRef}
            serviceName={printData.service.name}
            queueNumber={printData.queueNumber}
            registeredAt={new Date(printData.createTime).toLocaleString()}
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
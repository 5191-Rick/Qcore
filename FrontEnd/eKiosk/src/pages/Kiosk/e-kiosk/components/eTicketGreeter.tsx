import { useState, useEffect } from "react";
import { useSearchParams } from "react-router-dom";
import { getETicketApi, fetchETicketJwtApi } from "../../../../api/eKioskApi";
import { EticketRespond } from "../../../../types/EKiosk";
import { useETicketSignalR } from "../../../../context/SignalRContextEkiosk";

function EticketGreeter() {
  const [searchParams, setSearchParams] = useSearchParams();
  const { eTicketHub, isConnected, subscribeToQueue } = useETicketSignalR();

  const [ticket, setTicket] = useState<EticketRespond | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string>("");
  const [isMyTurnCalled, setIsMyTurnCalled] = useState<boolean>(false);

  // Initial ticket load - handles QR code scan
  useEffect(() => {
    const loadTicket = async () => {
      const queueGuid = searchParams.get("queueGuid");

      let jwtToken = localStorage.getItem("eticket_jwt_token");

      if (queueGuid) {
        try {
          jwtToken = await fetchETicketJwtApi(queueGuid);
          localStorage.setItem("eticket_jwt_token", jwtToken);
          console.log("JWT token fetched and stored successfully");

          // Clean up URL
          setSearchParams({});
          console.log("queueGuid removed from URL");
        } catch (err) {
          console.error("Error fetching JWT token:", err);
          setError("Failed to load ticket. Please scan the QR code again.");
          setIsLoading(false);
          return;
        }
      }

      // Now load ticket with token
      if (jwtToken) {
        try {
          const ticketData = await getETicketApi(jwtToken);
          setTicket(ticketData);
          setError("");

          // Check initial status
          if (
            ticketData.statusId === 2 ||
            ticketData.statusName === "Serving"
          ) {
            setIsMyTurnCalled(true);
          } else {
            setIsMyTurnCalled(false);
          }
        } catch (err) {
          console.error("Error loading ticket:", err);

          // If JWT is invalid, clear it and show error
          localStorage.removeItem("eticket_jwt_token");

          const errorMessage =
            err instanceof Error
              ? err.message
              : "Failed to load ticket details. Please scan the QR code again.";
          setError(errorMessage);
        } finally {
          setIsLoading(false);
        }
      } else {
        setError(
          "No ticket found. Please scan the QR code to view your queue.",
        );
        setIsLoading(false);
      }
    };

    loadTicket();
  }, [searchParams, setSearchParams]);

  useEffect(() => {
    if (!ticket || !eTicketHub || !isConnected) return;

    subscribeToQueue(ticket.guid, ticket.service.guid);

    const handleQueueStatusChanged = async (serviceGuid: string) => {
      console.log("Queue status changed for:", serviceGuid);

      try {
        const jwtToken = localStorage.getItem("eticket_jwt_token");
        if (jwtToken) {
          const updatedTicket = await getETicketApi(jwtToken);
          console.log("Ticket updated:", updatedTicket);

          if (
            updatedTicket.statusId === 2 ||
            updatedTicket.statusName === "Serving"
          ) {
            setIsMyTurnCalled(true);
            console.log(
              "My turn has been called! Status:",
              updatedTicket.statusName,
            );
          } else {
            setIsMyTurnCalled(false);
          }

          setTicket(updatedTicket);
        }
      } catch (err) {
        console.error("Error refetching ticket:", err);
      }
    };

    eTicketHub.on("QueueStatusChanged", handleQueueStatusChanged);

    return () => {
      eTicketHub.off("QueueStatusChanged", handleQueueStatusChanged);
    };
  }, [
    ticket?.guid,
    ticket?.service.guid,
    eTicketHub,
    isConnected,
    subscribeToQueue,
  ]);

  const peopleAhead = ticket
    ? ticket.currentPosition > 0
      ? ticket.currentPosition - 1
      : 0
    : 0;
  const isNextInLine = peopleAhead === 0 && !isMyTurnCalled;
  const ticketColor = isMyTurnCalled
    ? "from-green-400 to-green-700"
    : "from-red-200 to-red-700";

  const handleRetry = () => {
    localStorage.removeItem("eticket_jwt_token");
    window.location.reload();
  };

  if (isLoading) {
    return (
      <div className="min-h-screen bg-lg-gradient-2 flex items-center justify-center p-4">
        <div className="bg-white rounded-2xl shadow-xl p-8 max-w-md w-full text-center">
          <div className="animate-spin rounded-full h-16 w-16 border-b-4 border-blue-600 mx-auto mb-4"></div>
          <h2 className="text-xl font-semibold text-gray-800 mb-2">
            Loading Your Ticket
          </h2>
          <p className="text-gray-600">Please wait...</p>
        </div>
      </div>
    );
  }

  if (error || !ticket) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-red-50 to-pink-100 flex items-center justify-center p-4">
        <div className="bg-white rounded-2xl shadow-xl p-8 max-w-md w-full text-center">
          <div className="text-6xl mb-4">❌</div>
          <h2 className="text-2xl font-bold text-gray-800 mb-4">
            Unable to Load Ticket
          </h2>
          <p className="text-gray-600 mb-6">{error || "Ticket not found"}</p>
          <button
            onClick={handleRetry}
            className="w-full py-3 px-4 bg-blue-600 text-white font-semibold rounded-lg hover:bg-blue-700 transition-colors cursor-pointer"
          >
            Retry
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-lg-gradient-2">
      {/* Header */}
      <div className="bg-white shadow-sm border-b border-gray-200">
        <div className="max-w-2xl mx-auto px-4 py-4">
          <h1 className="text-2xl font-bold text-gray-800">
            Welcome to LG Electronics
          </h1>
        </div>
      </div>

      {/* Ticket Content */}
      <div className="max-w-2xl mx-auto p-4">
        <div className="bg-white rounded-3xl shadow-2xl overflow-hidden mb-4">
          <div
            className={`bg-gradient-to-br ${ticketColor} text-white p-8 text-center transition-all duration-500`}
          >
            <p className="text-sm font-medium opacity-90 mb-2">QUEUE NUMBER</p>
            <h1 className="text-7xl font-bold mb-4 tracking-wider">
              {ticket.queueNumber}
            </h1>
            <div className="inline-flex items-center gap-2 bg-white/20 backdrop-blur-sm rounded-full px-6 py-2">
              <span className="text-sm font-semibold">{ticket.statusName}</span>
            </div>
          </div>

          <div className="p-6 space-y-4">
            <div className="flex items-center justify-between py-3 border-b border-gray-200">
              <div className="flex items-center gap-3">
                <div>
                  <p className="text-xs text-gray-500 font-medium">Service</p>
                  <p className="text-base font-semibold text-gray-800">
                    {ticket.service.name}
                  </p>
                </div>
              </div>
            </div>

            <div className="flex items-center justify-between py-3 border-b border-gray-200">
              <div className="flex items-center gap-3 w-full">
                <div className="flex-1">
                  <p className="text-xs text-gray-500 font-medium">Message</p>
                  <p
                    className={`text-2xl font-bold ${
                      ticket.statusName === "Serving"
                        ? "animate-pulse text-blue-600"
                        : ticket.statusName === "Ended"
                          ? "text-green-600"
                          : "text-gray-800"
                    }`}
                  >
                    {ticket.statusName === "Serving"
                      ? `Please proceed to counter ${ticket.servicePointName}`
                      : ticket.statusName === "Ended"
                        ? "Thank you for using LG"
                        : ticket.statusName === "Stored"
                          ? "Please approach the staff for more assistance"
                          : ticket.statusName === "Missed"
                            ? "You have missed your queue. Please approach the staff for more assistance"
                            : isNextInLine
                              ? "You are next! Please proceed to the waiting area now."
                              : `${peopleAhead} people ahead of you`}
                  </p>
                </div>
              </div>
            </div>

            <div className="flex items-center justify-between py-3">
              <div className="flex items-center gap-3">
                <div className="w-10 h-10 bg-green-100 rounded-full flex items-center justify-center">
                  <svg
                    className="w-5 h-5 text-green-600"
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z"
                    />
                  </svg>
                </div>
                <div>
                  <p className="text-xs text-gray-500 font-medium">
                    Registered At
                  </p>
                  <p className="text-base font-semibold text-gray-800">
                    {new Date(ticket.createTime).toLocaleTimeString([], {
                      hour: "2-digit",
                      minute: "2-digit",
                      hour12: true,
                    })}
                  </p>
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Info Box */}
        <div
          className={`${isMyTurnCalled ? "bg-blue-50 border-blue-200" : "bg-blue-50 border-blue-200"} border rounded-2xl p-4 transition-all duration-500`}
        >
          <div className="flex items-start gap-3">
            <svg
              className={`w-5 h-5 ${isMyTurnCalled ? "text-blue-600" : "text-blue-600"} flex-shrink-0 mt-0.5`}
              fill="currentColor"
              viewBox="0 0 20 20"
            >
              <path
                fillRule="evenodd"
                d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7-4a1 1 0 11-2 0 1 1 0 012 0zM9 9a1 1 0 000 2v3a1 1 0 001 1h1a1 1 0 100-2v-3a1 1 0 00-1-1H9z"
                clipRule="evenodd"
              />
            </svg>
            <div>
              <p className="text-sm font-semibold text-black">
                Please stay nearby and wait for your queue to be called.
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default EticketGreeter;

import { useState, useEffect } from "react";
import { useNavigate, useSearchParams } from "react-router-dom";
import {
  generateJwtTokenApi,
  getServiceListApi,
  createQueueApi,
  fetchHasActiveETicketApi,
} from "../../../../api/eKioskApi";
import { EKioskService } from "../../../../types/EKiosk";

interface EKioskTakeQueueProps {}

function EKioskTakeQueue({}: EKioskTakeQueueProps) {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();

  // Authentication state
  const [jwtToken, setKioskJwtToken] = useState<string>("");
  const [isAuthenticating, setIsAuthenticating] = useState<boolean>(true);
  const [authError, setAuthError] = useState<string>("");

  // Service selection state
  const [services, setServices] = useState<EKioskService[]>([]);
  const [loadingServices, setLoadingServices] = useState<boolean>(false);
  const [servicesError, setServicesError] = useState<string>("");
  const [selectedServiceGuid, setSelectedServiceGuid] = useState<string>("");

  // Queue creation state
  const [isCreatingQueue, setIsCreatingQueue] = useState<boolean>(false);

  useEffect(() => {
    const checkExistingTicket = async () => {
      const existingToken = localStorage.getItem("eticket_jwt_token");

      if (existingToken) {
        try {
          const hasActiveTicket = await fetchHasActiveETicketApi(existingToken);

          if (hasActiveTicket) {
            navigate("/eticket", { replace: true });
            return;
          } else {
            localStorage.removeItem("eticket_jwt_token");
          }
        } catch (err) {
          console.error("Error checking existing ticket:", err);
          localStorage.removeItem("eticket_jwt_token");
        }
      }
    };

    checkExistingTicket();
  }, [navigate]);

  useEffect(() => {
    const authenticate = async () => {
      const code = searchParams.get("guid");
      const totp = searchParams.get("totp");

      if (!code || !totp) {
        setAuthError("Invalid QR code. Missing required parameters.");
        setIsAuthenticating(false);
        return;
      }

      try {
        const token = await generateJwtTokenApi(code, totp);
        setKioskJwtToken(token);
        setAuthError("");
        await loadServices(token);
      } catch (err) {
        console.error("Authentication error:", err);
        const errorMessage =
          err instanceof Error
            ? err.message
            : "Failed to authenticate. The QR code may have expired. Please scan the QR code again.";
        setAuthError(errorMessage);
      } finally {
        setIsAuthenticating(false);
      }
    };

    authenticate();
  }, [searchParams]);

  // Load available services
  const loadServices = async (token: string) => {
    setLoadingServices(true);
    setServicesError("");

    try {
      const serviceList = await getServiceListApi(token);
      setServices(serviceList);
    } catch (err) {
      console.error("Error loading services:", err);
      const errorMessage =
        err instanceof Error
          ? err.message
          : "Failed to load services. Please try again.";
      setServicesError(errorMessage);
    } finally {
      setLoadingServices(false);
    }
  };

  const handleCreateQueue = async () => {
    // Validation
    if (!selectedServiceGuid) {
      alert("Please select a service");
      return;
    }

    setIsCreatingQueue(true);

    try {
      const ticketJwtToken: string = await createQueueApi(
        selectedServiceGuid,
        jwtToken,
      );
      localStorage.setItem("eticket_jwt_token", ticketJwtToken);
      navigate("/eticket", { replace: true });
    } catch (err) {
      console.error("Error creating queue:", err);
      const errorMessage =
        err instanceof Error
          ? err.message
          : "Failed to create queue. Please try again.";
      alert(errorMessage);
    } finally {
      setIsCreatingQueue(false);
    }
  };

  // Loading state - Authenticating
  if (isAuthenticating) {
    return (
      <div className="min-h-screen bg-lg-gradient-2 flex items-center justify-center p-4">
        <div className="bg-white rounded-2xl shadow-xl p-8 max-w-md w-full text-center">
          <div className="animate-spin rounded-full h-16 w-16 border-b-4 border-blue-600 mx-auto mb-4"></div>
          <h2 className="text-xl font-semibold text-gray-800 mb-2">
            Verifying QR Code
          </h2>
          <p className="text-gray-600">
            Please wait while we authenticate your request...
          </p>
        </div>
      </div>
    );
  }

  // Error state Authentication failed
  if (authError) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-red-50 to-pink-100 flex items-center justify-center p-4">
        <div className="bg-white rounded-2xl shadow-xl p-8 max-w-md w-full text-center">
          <div className="text-6xl mb-4">❌</div>
          <h2 className="text-2xl font-bold text-gray-800 mb-4">
            Authentication Failed
          </h2>
          <p className="text-gray-600 mb-6">{authError}</p>
          <div className="space-y-3">
            <button
              onClick={() => window.location.reload()}
              className="w-full py-3 px-4 bg-blue-600 text-white font-semibold rounded-lg hover:bg-blue-700 transition-colors"
            >
              Try Again
            </button>
            <p className="text-sm text-gray-500">
              Please scan the QR code again from the kiosk
            </p>
          </div>
        </div>
      </div>
    );
  }

  // Success Show queue creation UI
  return (
    <div className="min-h-screen bg-lg-gradient-2">
      {/* Header */}
      <div className="bg-white shadow-sm border-b border-gray-200">
        <div className="max-w-2xl mx-auto px-4 py-4">
          <h1 className="text-2xl font-bold text-gray-800">
            Queue Registration
          </h1>
          <p className="text-sm text-gray-600 mt-1">
            Select a service to join the queue
          </p>
        </div>
      </div>

      {/* Content */}
      <div className="max-w-2xl mx-auto p-4">
        <div className="bg-white rounded-2xl shadow-lg p-6">
          {/* Success Message */}
          <div className="mb-6">
            <div className="flex items-center gap-3 mb-4">
              <div>
                <h3 className="text-lg font-semibold text-gray-900">
                  Services
                </h3>
              </div>
            </div>
          </div>

          {/* Service Selection */}
          <div className="mb-6">
            {/* Loading Services */}
            {loadingServices && (
              <div className="text-center py-8">
                <div className="animate-spin rounded-full h-12 w-12 border-b-4 border-blue-600 mx-auto mb-3"></div>
                <p className="text-sm text-gray-600">Loading services...</p>
              </div>
            )}

            {/* Services Error */}
            {servicesError && (
              <div className="bg-red-50 border border-red-200 rounded-lg p-4 mb-4">
                <p className="text-sm text-red-800">{servicesError}</p>
                <button
                  onClick={() => loadServices(jwtToken)}
                  className="mt-2 text-sm text-red-600 underline"
                >
                  Try Again
                </button>
              </div>
            )}

            {/* Service List */}
            {!loadingServices && !servicesError && services.length > 0 && (
              <div className="space-y-3">
                {services.map((service) => (
                  <label
                    key={service.guid}
                    className={`block border-2 rounded-xl p-4 cursor-pointer transition-all ${
                      selectedServiceGuid === service.guid
                        ? "border-blue-500 bg-blue-50"
                        : "border-gray-200 hover:border-blue-300"
                    }`}
                  >
                    <input
                      type="radio"
                      name="service"
                      value={service.guid}
                      checked={selectedServiceGuid === service.guid}
                      onChange={(e) => setSelectedServiceGuid(e.target.value)}
                      className="sr-only"
                    />
                    <div className="flex items-center justify-between">
                      <div>
                        <p className="font-semibold text-gray-800">
                          {service.name}
                        </p>
                      </div>
                      {selectedServiceGuid === service.guid && (
                        <svg
                          className="w-6 h-6 text-blue-600"
                          fill="none"
                          stroke="currentColor"
                          viewBox="0 0 24 24"
                        >
                          <path
                            strokeLinecap="round"
                            strokeLinejoin="round"
                            strokeWidth={2}
                            d="M5 13l4 4L19 7"
                          />
                        </svg>
                      )}
                    </div>
                  </label>
                ))}
              </div>
            )}

            {/* No Services */}
            {!loadingServices && !servicesError && services.length === 0 && (
              <div className="text-center py-8 border-2 border-dashed border-gray-300 rounded-xl">
                <p className="text-gray-600">
                  No services available at the moment
                </p>
              </div>
            )}
          </div>

          {/* Create Queue Button */}
          <button
            onClick={handleCreateQueue}
            disabled={isCreatingQueue || !selectedServiceGuid}
            className={`w-full py-4 px-6 font-semibold rounded-xl transition-all ${
              isCreatingQueue || !selectedServiceGuid
                ? "bg-gray-300 text-gray-500 cursor-not-allowed"
                : "bg-blue-600 text-white hover:bg-blue-700 shadow-lg hover:shadow-xl"
            }`}
          >
            {isCreatingQueue ? (
              <span className="flex items-center justify-center gap-2">
                <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
                Creating Queue...
              </span>
            ) : (
              "Take Queue"
            )}
          </button>
        </div>
      </div>
    </div>
  );
}

export default EKioskTakeQueue;

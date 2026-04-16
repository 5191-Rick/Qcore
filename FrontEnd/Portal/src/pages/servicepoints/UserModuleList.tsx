import React, { useEffect, useState, useRef } from "react";
import { useNavigate } from "react-router-dom";
import { fetchServicePointModulesApi } from "../../api/queueApi";
import { fetchUserModuleListApi } from "../../api/moduleApi.ts";
import UserMenu from "./components/UserMenu";
import { useUserContext } from "../hooks/useUserContext";
import { UserModule } from "../../types/Module";

const BACKGROUND_IMAGE_PATH = "/images/module.png";

interface ServicePoint {
  guid: string;
  name: string;
}
const MODULE_IDS = {
  SERVICE_POINT: 2,
  CONFIGURATION: 3,
  GREETER: 4,
  REPORT: 5,
} as const;

const UserModuleListPage: React.FC = () => {
  const [userModules, setUserModules] = useState<UserModule[]>([]);
  const [servicePoints, setServicePoints] = useState<ServicePoint[]>([]);
  const [selectedModuleId, setSelectedModuleId] = useState<number | "">("");
  const [selectedServicePointGuid, setSelectedServicePointGuid] = useState("");
  const [loadingModules, setLoadingModules] = useState(true);
  const [loadingServicePoints, setLoadingServicePoints] = useState(false);
  const [isModuleDropdownOpen, setIsModuleDropdownOpen] = useState(false);
  const [isServicePointDropdownOpen, setIsServicePointDropdownOpen] =
    useState(false);

  const moduleDropdownRef = useRef<HTMLDivElement>(null);
  const servicePointDropdownRef = useRef<HTMLDivElement>(null);

  const { username } = useUserContext();
  const navigate = useNavigate();

  // Close dropdowns when clicking outside
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (
        moduleDropdownRef.current &&
        !moduleDropdownRef.current.contains(event.target as Node)
      ) {
        setIsModuleDropdownOpen(false);
      }
      if (
        servicePointDropdownRef.current &&
        !servicePointDropdownRef.current.contains(event.target as Node)
      ) {
        setIsServicePointDropdownOpen(false);
      }
    };

    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  // Prevent back navigation
  useEffect(() => {
    window.history.pushState(null, "", window.location.href);
    window.onpopstate = () => {
      window.history.go(1);
    };

    return () => {
      window.onpopstate = null;
    };
  }, []);

  // Fetch user modules on mount
  useEffect(() => {
    const fetchModules = async () => {
      try {
        setLoadingModules(true);
        const modulesData = await fetchUserModuleListApi();
        setUserModules(modulesData);
      } catch (err) {
        console.error("Error fetching user modules:", err);
        alert("Failed to load modules. Please try again.");
      } finally {
        setLoadingModules(false);
      }
    };

    fetchModules();
  }, []);

  // Fetch service points when Service Point module is selected
  useEffect(() => {
    const fetchServicePoints = async () => {
      if (selectedModuleId === MODULE_IDS.SERVICE_POINT) {
        try {
          setLoadingServicePoints(true);
          const servicePointsData = await fetchServicePointModulesApi();
          setServicePoints(servicePointsData);
        } catch (err) {
          console.error("Error fetching service points:", err);
          alert("Failed to load service points. Please try again.");
        } finally {
          setLoadingServicePoints(false);
        }
      } else {
        // Clear service points if another module is selected
        setServicePoints([]);
        setSelectedServicePointGuid("");
      }
    };

    fetchServicePoints();
  }, [selectedModuleId]);

  // Handle module selection
  const handleModuleSelect = (moduleId: number) => {
    setSelectedModuleId(moduleId);
    setIsModuleDropdownOpen(false);
  };

  // Handle service point selection
  const handleServicePointSelect = (guid: string, name: string) => {
    setSelectedServicePointGuid(guid);
    setIsServicePointDropdownOpen(false);
    localStorage.setItem("selectedServicePointName", name);
  };

  // Handle form submission and navigation
  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    if (!selectedModuleId) {
      alert("Please select a module.");
      return;
    }

    // Service Point requires a service point selection
    if (selectedModuleId === MODULE_IDS.SERVICE_POINT) {
      if (!selectedServicePointGuid) {
        alert("Please select a service point.");
        return;
      }
      localStorage.setItem("selectedModuleGuid", selectedServicePointGuid);
      navigate("/servicepoint");
      return;
    }

    // Navigate based on selected module
    switch (selectedModuleId) {
      case MODULE_IDS.CONFIGURATION:
        navigate("/configuration");
        break;
      case MODULE_IDS.GREETER:
        navigate("/greeter");
        break;
      case MODULE_IDS.REPORT:
        navigate("/report");
        break;
      default:
        alert("Invalid module selection.");
    }
  };

  // Check if Service Point module is selected
  const isServicePointSelected = selectedModuleId === MODULE_IDS.SERVICE_POINT;

  // Get selected module name
  const selectedModuleName =
    userModules.find((m) => m.id === selectedModuleId)?.name ||
    "-- Select Module --";

  // Get selected service point name
  const selectedServicePointName =
    servicePoints.find((sp) => sp.guid === selectedServicePointGuid)?.name ||
    "-- Select Service Point --";

  return (
    <div className="min-h-screen flex flex-col">
      {/* White Header Bar with UserMenu */}
      <div className="bg-white border-b border-gray-200 shadow-sm z-20">
        <div className="px-4 py-3 flex justify-end">
          <UserMenu username={username} />
        </div>
      </div>

      {/* Main Content Area with Background */}
      <div
        className="flex-1 flex flex-col items-center justify-center relative"
        style={{
          backgroundImage: `url(${BACKGROUND_IMAGE_PATH})`,
          backgroundSize: "cover",
          backgroundPosition: "center",
          backgroundRepeat: "no-repeat",
        }}
      >
        {/* Module Selection Form */}
        <form
          onSubmit={handleSubmit}
          className="bg-white p-8 rounded-lg shadow-xl w-full max-w-md relative z-10"
        >
          <h2 className="text-2xl font-semibold mb-6 text-gray-800">
            Select a Module
          </h2>

          {/* User Module Dropdown */}
          <div className="mb-4" ref={moduleDropdownRef}>
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Module
            </label>
            <div className="relative">
              <button
                type="button"
                onClick={() =>
                  !loadingModules &&
                  setIsModuleDropdownOpen(!isModuleDropdownOpen)
                }
                className="w-full border border-gray-300 rounded-lg p-3 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-pointer disabled:cursor-not-allowed disabled:bg-gray-100 text-left flex justify-between items-center"
                disabled={loadingModules}
              >
                <span
                  className={
                    selectedModuleId === "" ? "text-gray-400" : "text-gray-900"
                  }
                >
                  {selectedModuleName}
                </span>
                <svg
                  className={`w-5 h-5 text-gray-400 transition-transform ${isModuleDropdownOpen ? "rotate-180" : ""}`}
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth={2}
                    d="M19 9l-7 7-7-7"
                  />
                </svg>
              </button>

              {isModuleDropdownOpen && !loadingModules && (
                <div className="absolute z-10 w-full mt-1 bg-white border border-gray-300 rounded-lg shadow-lg max-h-60 overflow-y-auto">
                  {userModules.map((module) => (
                    <button
                      key={module.id}
                      type="button"
                      onClick={() => handleModuleSelect(module.id)}
                      className="w-full text-left px-4 py-3 hover:bg-blue-50 cursor-pointer transition-colors"
                    >
                      {module.name}
                    </button>
                  ))}
                </div>
              )}
            </div>
            {loadingModules && (
              <p className="text-sm text-gray-500 mt-1">Loading modules...</p>
            )}
          </div>

          {/* Service Point Dropdown - Only shown when Service Point is selected */}
          {isServicePointSelected && (
            <div className="mb-4 animate-fadeIn" ref={servicePointDropdownRef}>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Service Point
              </label>
              <div className="relative">
                <button
                  type="button"
                  onClick={() =>
                    !loadingServicePoints &&
                    setIsServicePointDropdownOpen(!isServicePointDropdownOpen)
                  }
                  className="w-full border border-gray-300 rounded-lg p-3 focus:outline-none focus:ring-2 focus:ring-blue-500 cursor-pointer disabled:cursor-not-allowed disabled:bg-gray-100 text-left flex justify-between items-center"
                  disabled={loadingServicePoints}
                >
                  <span
                    className={
                      selectedServicePointGuid === ""
                        ? "text-gray-400"
                        : "text-gray-900"
                    }
                  >
                    {selectedServicePointName}
                  </span>
                  <svg
                    className={`w-5 h-5 text-gray-400 transition-transform ${isServicePointDropdownOpen ? "rotate-180" : ""}`}
                    fill="none"
                    stroke="currentColor"
                    viewBox="0 0 24 24"
                  >
                    <path
                      strokeLinecap="round"
                      strokeLinejoin="round"
                      strokeWidth={2}
                      d="M19 9l-7 7-7-7"
                    />
                  </svg>
                </button>

                {isServicePointDropdownOpen && !loadingServicePoints && (
                  <div className="absolute z-10 w-full mt-1 bg-white border border-gray-300 rounded-lg shadow-lg max-h-60 overflow-y-auto">
                    {servicePoints.map((sp) => (
                      <button
                        key={sp.guid}
                        type="button"
                        onClick={() =>
                          handleServicePointSelect(sp.guid, sp.name)
                        }
                        className="w-full text-left px-4 py-3 hover:bg-blue-50 cursor-pointer transition-colors"
                      >
                        {sp.name}
                      </button>
                    ))}
                  </div>
                )}
              </div>
              {loadingServicePoints && (
                <p className="text-sm text-gray-500 mt-1">
                  Loading service points...
                </p>
              )}
            </div>
          )}

          {/* Submit Button */}
          <button
            type="submit"
            className="w-full bg-primary text-white py-3 rounded-lg hover:bg-hover transition-colors duration-200 font-medium disabled:opacity-30 disabled:cursor-not-allowed cursor-pointer"
            disabled={
              loadingModules || (isServicePointSelected && loadingServicePoints)
            }
          >
            {loadingModules ? "Loading..." : "Submit"}
          </button>

          {/* Show selected module description */}
          {selectedModuleId && (
            <div className="mt-4 p-3 bg-blue-50 rounded-lg">
              <p className="text-sm text-gray-700">
                {
                  userModules.find((m) => m.id === selectedModuleId)
                    ?.description
                }
              </p>
            </div>
          )}
        </form>

        <style>{`
          @keyframes fadeIn {
            from {
              opacity: 0;
              transform: translateY(-10px);
            }
            to {
              opacity: 1;
              transform: translateY(0);
            }
          }
          .animate-fadeIn {
            animation: fadeIn 0.3s ease-in-out;
          }
        `}</style>
      </div>
    </div>
  );
};

export default UserModuleListPage;
